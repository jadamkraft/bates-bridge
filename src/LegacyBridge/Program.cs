using LegacyBridge.Options;
using LegacyBridge.Services;
using LegacyBridge.Tools;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<ForensicDataOptions>(
    builder.Configuration.GetSection(ForensicDataOptions.SectionName));

builder.Services.AddSingleton<IForensicRecordStore, ForensicRecordStore>();
builder.Services.AddTransient<ForensicMcpTools>();

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithTools<ForensicMcpTools>();

var app = builder.Build();

app.MapMcp();
app.MapDefaultEndpoints();
app.MapGet("/", () => Results.Ok("LegacyBridge"));

app.Run();
