using KraftMesh.AgentOrchestrator;
using KraftMesh.AgentOrchestrator.Options;

AppContext.SetSwitch("Azure.Experimental.EnableGenAITracing", true);
AppContext.SetSwitch("Azure.Experimental.TraceGenAIMessageContent", true);

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();

builder.Services.Configure<FoundryAgentOptions>(
    builder.Configuration.GetSection(FoundryAgentOptions.SectionName));
builder.Services.AddHostedService<ForensicAuditorOrchestratorWorker>();

var host = builder.Build();
host.Run();
