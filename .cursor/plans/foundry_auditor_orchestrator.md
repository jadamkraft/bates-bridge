Implement Foundry Auditor Orchestrator



Scope



Build a dedicated orchestrator service (new project) that uses Azure.AI.Projects + Azure.Identity to run the Bates-Auditor agent, call LegacyBridge's MCP tool endpoint through the dev tunnel, and print both internal monologue/tool activity and final consolidated record to console.



Planned Changes











Create new worker/service project for orchestration (e.g. KraftMesh.AgentOrchestrator) with ServiceDefaults + OpenTelemetry setup similar to existing services.







Add NuGet dependencies in the new project:











Azure.AI.Projects







Azure.Identity







Add strongly-typed options for Foundry + MCP config (endpoint/project/agent model/deployment + dev tunnel URL) and bind from appsettings + environment variables.







Implement a hosted runner that:











Creates a Foundry AIProjectClient with DefaultAzureCredential







Defines/ensures agent named Bates-Auditor with the exact required instruction







Registers MCP tool configuration targeting the LegacyBridge dev tunnel URL







Starts a run and streams events (assistant thoughts/messages + tool calls/results) to console for “Internal Monologue” visibility







Prints final unified record payload returned after get\_forensic\_record execution







Update LegacyBridge dataset to include BT-9904 in \[legacy-forensic-mock.json](/workspaces/bates-bridge/src/LegacyBridge/Data/legacy-forensic-mock.json) so the requested investigation target exists.







Ensure LegacyBridge tool path remains compatible with the agent call contract (get\_forensic\_record + required source\_metadata still present).







Wire project into Aspire host in \[Program.cs](/workspaces/bates-bridge/src/KraftMesh.AppHost/Program.cs) with proper service references (WithReference() patterns) and startup ordering for local end-to-end runs.



Target Files











New: /workspaces/bates-bridge/src/KraftMesh.AgentOrchestrator/ (project, Program.cs, hosted service, options)







Update: \[Program.cs](/workspaces/bates-bridge/src/KraftMesh.AppHost/Program.cs)







Update: \[legacy-forensic-mock.json](/workspaces/bates-bridge/src/LegacyBridge/Data/legacy-forensic-mock.json)







Potential update: /workspaces/bates-bridge/src/LegacyBridge/Tools/ForensicMcpTools.cs (only if BT- format handling is needed for robustness)



Validation Plan











Run distributed app and verify orchestrator starts after dependencies.







Confirm console shows streamed run lifecycle including tool invocation events.







Confirm get\_forensic\_record is called for BT-9904 via tunnel URL.







Confirm final console output includes unified Bates + FHIR record and source\_metadata fields.





