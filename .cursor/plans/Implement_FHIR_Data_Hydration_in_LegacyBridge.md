Implement FHIR Data Hydration in LegacyBridge



Scope



Update LegacyBridge so get\_forensic\_record enriches local Bates records with patient demographics from the HAPI FHIR R4 server, while preserving required provenance metadata and degrading gracefully when remote FHIR is unavailable.



Planned Changes











Add NuGet dependencies to src/LegacyBridge/LegacyBridge.csproj:











Hl7.Fhir.R4







Microsoft.Extensions.Http.Resilience







Introduce a dedicated FHIR lookup service (new file under src/LegacyBridge/Services/) that:











Uses a named/typed HttpClient configured with a Standard Resilience Handler (AddStandardResilienceHandler) for retries + circuit breaker.







Constructs FhirClient targeting https://hapi.fhir.org/baseR4.







Searches Patient by MRN identifier and maps first matching result to { name, gender, birthDate }.







Returns a structured success/unavailable result instead of throwing for upstream outages/timeouts.







Extend response contracts in src/LegacyBridge/Models/ForensicToolPayload.cs:











Add clinicalData object (name, gender, birthDate) when available.







Add clinical\_data\_status field (e.g., available / unavailable).







Keep source\_metadata unchanged to satisfy MCP provenance requirements.







Register new service dependencies in src/LegacyBridge/Program.cs:











FHIR client/service registrations via DI.







Ensure MCP tool registration remains valid (WithTools<ForensicMcpTools>()) with no compile-time issues.







Update src/LegacyBridge/Tools/ForensicMcpTools.cs:











Keep local Bates lookup as the source of truth.







Extract externalMrn and call the new hydration service.







Merge local metadata + internal notes + hydrated clinical data into payload.







On FHIR failure, still return local payload with clinical\_data\_status: "unavailable".







Update JSON source generation context in src/LegacyBridge/Serialization/LegacyBridgeJsonContext.cs if new DTO types require serialization metadata.



Verification











Run required compile command exactly:











dotnet build src/LegacyBridge/LegacyBridge.csproj -m:1 /p:BuildInParallel=false







Validate there are no MCP tool registration errors/red squiggles by ensuring successful compile and valid DI wiring.







Spot-check payload semantics for both paths:











Known Bates + reachable FHIR => clinical\_data\_status: "available" + demographics present.







Known Bates + simulated/unreachable FHIR => clinical\_data\_status: "unavailable" + local metadata still returned.





