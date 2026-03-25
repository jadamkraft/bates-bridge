using Azure.AI.Agents.Persistent;
using Azure.AI.Projects;
using Azure.Identity;
using KraftMesh.AgentOrchestrator.Options;
using Microsoft.Extensions.Options;

namespace KraftMesh.AgentOrchestrator;

public sealed class ForensicAuditorOrchestratorWorker(
    IConfiguration configuration,
    IOptions<FoundryAgentOptions> options,
    ILogger<ForensicAuditorOrchestratorWorker> logger) : BackgroundService
{
    private const string AgentName = "Bates-Auditor";
    private const string AgentInstruction =
        "You are a hospital forensic auditor. Use the get_forensic_record tool to investigate the patient with BatesID 'BT-9904'. Compare the internal audit notes with the clinical FHIR data and report any naming or status mismatches.";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Run once on startup; this service is an orchestrator task.
        await RunForensicAuditAsync(stoppingToken);
    }

    private async Task RunForensicAuditAsync(CancellationToken cancellationToken)
    {
        var resolved = ResolveOptions();
        ValidateOptions(resolved);

        Console.WriteLine($"[THOUGHTS] Starting forensic run for agent '{AgentName}'.");
        Console.WriteLine($"[THOUGHTS] MCP server '{resolved.McpServerLabel}' at {resolved.McpServerUrl}");

        var projectClient = new AIProjectClient(
            new Uri(resolved.ProjectEndpoint, UriKind.Absolute),
            new DefaultAzureCredential());
        var agentsClient = projectClient.GetPersistentAgentsClient();

        MCPToolDefinition mcpTool = new(resolved.McpServerLabel, resolved.McpServerUrl);
        mcpTool.AllowedTools.Add("get_forensic_record");

        PersistentAgent agent = agentsClient.Administration.CreateAgent(
            model: resolved.ModelDeployment,
            name: AgentName,
            instructions: AgentInstruction,
            tools: [mcpTool]);

        PersistentAgentThread thread = agentsClient.Threads.CreateThread();
        agentsClient.Messages.CreateMessage(
            thread.Id,
            MessageRole.User,
            "Run the forensic reconciliation now and include the unified record.");

        MCPToolResource mcpToolResource = new(resolved.McpServerLabel)
        {
            RequireApproval = new MCPApproval("never")
        };
        ToolResources toolResources = mcpToolResource.ToToolResources();

        ThreadRun run = agentsClient.Runs.CreateRun(thread, agent, toolResources);
        Console.WriteLine($"[THOUGHTS] Created run {run.Id} for thread {thread.Id}.");

        while (run.Status == RunStatus.Queued
            || run.Status == RunStatus.InProgress
            || run.Status == RunStatus.RequiresAction)
        {
            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            run = agentsClient.Runs.GetRun(thread.Id, run.Id);

            Console.WriteLine($"[THOUGHTS] Run status: {run.Status}");

            if (run.Status == RunStatus.RequiresAction &&
                run.RequiredAction is SubmitToolApprovalAction toolApprovalAction)
            {
                var toolApprovals = new List<ToolApproval>();
                foreach (var toolCall in toolApprovalAction.SubmitToolApproval.ToolCalls)
                {
                    if (toolCall is RequiredMcpToolCall mcpToolCall)
                    {
                        Console.WriteLine($"[TOOL_CALLS] Approving tool call '{mcpToolCall.Name}' with args: {mcpToolCall.Arguments}");
                        toolApprovals.Add(new ToolApproval(mcpToolCall.Id, approve: true));
                    }
                }

                if (toolApprovals.Count > 0)
                {
                    run = agentsClient.Runs.SubmitToolOutputsToRun(
                        run,
                        toolOutputs: [],
                        toolApprovals);
                }
            }
        }

        if (run.Status == RunStatus.Failed || run.Status == RunStatus.Cancelled || run.Status == RunStatus.Expired)
        {
            throw new InvalidOperationException($"Run ended with {run.Status}. {run.LastError?.Message}");
        }

        var messages = agentsClient.Messages.GetMessages(
            threadId: thread.Id,
            order: ListSortOrder.Ascending);

        foreach (var message in messages)
        {
            foreach (var contentItem in message.ContentItems)
            {
                if (contentItem is MessageTextContent textItem)
                {
                    var prefix = message.Role == MessageRole.Agent ? "[FINAL_RECONCILIATION]" : "[THOUGHTS]";
                    Console.WriteLine($"{prefix} {textItem.Text}");
                }
            }
        }

        logger.LogInformation("Forensic audit run {RunId} completed.", run.Id);
    }

    private FoundryAgentOptions ResolveOptions()
    {
        var resolved = new FoundryAgentOptions
        {
            ProjectEndpoint = options.Value.ProjectEndpoint,
            ModelDeployment = options.Value.ModelDeployment,
            McpServerLabel = string.IsNullOrWhiteSpace(options.Value.McpServerLabel)
                ? "legacybridge"
                : options.Value.McpServerLabel,
            McpServerUrl = options.Value.McpServerUrl
        };

        if (string.IsNullOrWhiteSpace(resolved.McpServerUrl))
        {
            resolved.McpServerUrl =
                configuration["services:legacybridge-public:https:0"] ??
                configuration["services__legacybridge-public__https__0"] ??
                string.Empty;
        }

        return resolved;
    }

    private static void ValidateOptions(FoundryAgentOptions resolved)
    {
        if (string.IsNullOrWhiteSpace(resolved.ProjectEndpoint))
            throw new InvalidOperationException("FoundryAgent:ProjectEndpoint is required.");
        if (string.IsNullOrWhiteSpace(resolved.ModelDeployment))
            throw new InvalidOperationException("FoundryAgent:ModelDeployment is required.");
        if (string.IsNullOrWhiteSpace(resolved.McpServerUrl))
            throw new InvalidOperationException("FoundryAgent:McpServerUrl is required or must be discoverable from Aspire tunnel configuration.");
    }
}
