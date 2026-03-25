# Bates-Bridge

Bates-Bridge is a forward-deployed modernization platform for legacy document indexing, designed to convert static archival systems into an AI-native operating plane without forcing risky, big-bang replacement.

## Architectural Vision

### Bridging the legacy chasm with AI-native delivery

The architecture is intentionally built around continuity and acceleration:

- continuity of provenance, compliance, and operational uptime;
- acceleration of delivery through composable, observable services;
- controlled adoption of agentic workflows over legacy data boundaries.

Rather than replacing a legacy system in one move, Bates-Bridge establishes a modern envelope around it, exposes stable integration contracts, and progressively transfers responsibilities into cloud-native services.

## Pattern Implementation

### Strangler Fig Pattern with .NET 10 Aspire

Bates-Bridge operationalizes the Strangler Fig Pattern through .NET 10 Aspire orchestration:

- `KraftMesh.AppHost` defines service topology and dependency flow.
- `LegacyBridge` encapsulates legacy forensic/indexing sources behind MCP tools.
- `KraftMesh.AgentOrchestrator` consumes MCP endpoints for automated reconciliation.
- `KraftMesh.Api` and `KraftMesh.Client` absorb modernized capabilities over time.

This model allows incremental decommissioning of legacy pathways while preserving service continuity and auditability.

## Self-Healing & Observability

### Pipeline health with Aspire `ServiceDefaults`

`KraftMesh.ServiceDefaults` provides a reliability baseline across services:

- OpenTelemetry traces and metrics (`AspNetCore`, runtime, `HttpClient`).
- standardized resilience handlers on outbound HTTP traffic.
- service discovery defaults to minimize environment drift.
- health surfaces (`/health`, `/alive`) for readiness and liveness visibility.

The result is a self-healing posture where faults are surfaced quickly, retries are consistent, and pipeline integrity is continuously observable in Aspire.

## Agentic Orchestration

### Model Context Protocol (MCP) as the control contract

MCP is the interoperability layer between agent reasoning and legacy records:

- `LegacyBridge` publishes MCP tools with mandatory `source_metadata`.
- provenance payloads include `BatesNumber`, `PageNumber`, and `BoundingBox`.
- `KraftMesh.AgentOrchestrator` drives reconciliation flows through those typed tool contracts.

This creates an inspectable, governable, AI-enabled bridge that is enterprise-safe by design.

## Repository Structure

| Project | Purpose |
| --- | --- |
| `KraftMesh.AppHost` | Aspire orchestration and service composition |
| `KraftMesh.ServiceDefaults` | Shared observability, resilience, and health defaults |
| `LegacyBridge` | MCP façade over legacy indexing/forensic records |
| `KraftMesh.AgentOrchestrator` | Agent execution service |
| `KraftMesh.Api` | Modern API surface |
| `KraftMesh.Client` | Blazor WebAssembly front end |
| `KraftMesh.Core` / `KraftMesh.Infrastructure` | Domain model and persistence |

## Local Run (container-safe)

```bash
dotnet build src/KraftMesh.AppHost/KraftMesh.AppHost.csproj -m:1 /p:BuildInParallel=false
dotnet run --project src/KraftMesh.AppHost
```

Open the Aspire dashboard URL emitted by `AppHost` to inspect traces, health, and service dependencies.
