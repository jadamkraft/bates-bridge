using LegacyBridge.Options;
using LegacyBridge.Services;
using LegacyBridge.Tools;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.Configure<ForensicDataOptions>(
    builder.Configuration.GetSection(ForensicDataOptions.SectionName));

builder.Services.AddHttpClient(FhirLookupService.FhirHttpClientName, client =>
{
    client.BaseAddress = new Uri("https://hapi.fhir.org/baseR4", UriKind.Absolute);
}).AddStandardResilienceHandler();

builder.Services.AddSingleton<IForensicRecordStore, ForensicRecordStore>();
builder.Services.AddSingleton<IFhirLookupService, FhirLookupService>();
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
