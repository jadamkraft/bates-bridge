namespace KraftMesh.AgentOrchestrator.Options;

public sealed class FoundryAgentOptions
{
    public const string SectionName = "FoundryAgent";

    public string ProjectEndpoint { get; set; } = string.Empty;

    public string ModelDeployment { get; set; } = string.Empty;

    public string McpServerLabel { get; set; } = "legacybridge";

    public string McpServerUrl { get; set; } = string.Empty;
}
