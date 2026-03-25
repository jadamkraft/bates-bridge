using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql").WithLifetime(ContainerLifetime.Persistent);
var db = sql.AddDatabase("database");

var api = builder.AddProject<Projects.KraftMesh_Api>("api")
    .WithHttpHealthCheck("/health")
    .WithReference(db);

var legacyBridge = builder.AddProject<Projects.LegacyBridge>("legacybridge")
    .WithHttpHealthCheck("/health");

var legacyBridgePublic = builder.AddDevTunnel("legacybridge-public")
    .WithReference(legacyBridge)
    .WithAnonymousAccess();

builder.AddProject<Projects.KraftMesh_AgentOrchestrator>("agentorchestrator")
    .WithReference(legacyBridge)
    .WithEnvironment("FoundryAgent__McpServerUrl", legacyBridgePublic.GetEndpoint("https"))
    .WaitFor(legacyBridge);

builder.AddProject<Projects.KraftMesh_Client>("client")
    .WithExternalHttpEndpoints()
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
