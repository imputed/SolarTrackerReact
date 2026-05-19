# SolarTracker Backend

.NET 10 Minimal API plus EF Core (SQLite) plus SignalR. The backend owns the
HTTP API for the Frontend, the realtime hub for the SoC devices, the persisted
solar-tracking domain, and the background loops that drive automatic
optimization and paired tilt/current capture.

## Runtime model

- Single ASP.NET Core process, runs in Docker as part of `docker compose up`.
- Listens on container port `8080`; the host port is `BACKEND_PORT` from
  `.env`.
- HTTP API at `/api/v1/...`. JSON only.
- SignalR hub at `/hubs/soc-interface`. WebSockets, bearer-token authenticated
  per SoC device.
- Health probe at `GET /health` (`200 OK` when the process is ready).
- OpenAPI metadata + Scalar reference under `/scalar/v1`, but only in the
  `Development` environment.
- Migrations run on startup via `MigrateSolarTrackerDatabaseAsync()` in IoC. The
  schema is defined by a single initial migration (`InitialCreate`). The SQLite
  file lives on the named volume `solartracker_data` (`/data/solartracker.db`
  inside the container). After a schema change, reset the volume
  (`docker compose down -v`) or delete the local database file before
  restarting; incremental upgrades from older migration histories are not
  supported.

## Project layout

| Project | Responsibility |
| ------- | -------------- |
| `SolarTracker.Domain` | Domain entities, value objects, hardware-port abstractions, domain services, error text catalog. |
| `SolarTracker.Application` | Use-case orchestration, DTOs, mappings, analyze contracts, realtime wire DTOs, logging messages. SoC pairing is split under `Services/Pairing/` behind `ISoCDevicePairingService`. |
| `SolarTracker.Infrastructure` | EF Core persistence, repositories, query handlers, analyze translation, hardware fakes, background services. |
| `SolarTracker.Api` | Minimal API endpoints, validation, SignalR hub, SoC-device bearer authentication, error handler, JSON serialization context. Does not define application interfaces; see [layering.md](layering.md). |
| `SolarTracker.IoC` | Composition root: registers application services, infrastructure services, hosted services. |
| `SolarTracker.Tests` | xUnit unit + integration tests (full host with throwaway SQLite). |

Dependency direction is strict: `Domain` -> none, `Application` -> `Domain`,
`Infrastructure` -> `Application` + `Domain`, `Api` -> `Application` + `Domain`,
`IoC` wires everything. EF Core is allowed only inside `Infrastructure`. GPIO
is not allowed anywhere; physical hardware lives in the SoC project.

## Documentation

| Document | Contents |
| -------- | -------- |
| [layering.md](layering.md) | Api vs Application boundaries, per-project `Enums/` folders |
| [domain.md](domain.md) | Domain entities and hardware inventory rules |
| [api.md](api.md) | Versioned HTTP routes, analyze conventions, SoC pairing |
| [realtime.md](realtime.md) | SignalR hub, SoC hub methods, hardware port adapters |
| [operations.md](operations.md) | Background services, security, logging, migrations, tests |

## Configuration

The Backend reads configuration from `appsettings.json` plus environment
variables. Variables used in `docker compose`:

| Variable | Purpose |
| -------- | ------- |
| `ASPNETCORE_ENVIRONMENT` | `Production` in containers, `Development` for local debugging. |
| `BACKEND_LOG_LEVEL` (`Logging__LogLevel__Default`) | Default log level (`Trace` … `Critical`). |
| `BACKEND_LOG_DIRECTORY` (`Logging__FileRetention__Directory`) | Rolling log-file directory; use a named volume in containers (default `/var/log/solartracker`). |
| `BACKEND_LOG_RETENTION_DAYS` (`Logging__FileRetention__RetentionDays`) | Days of rolling log files to keep (default `7`, minimum `1`). |
| `BACKEND_CONNECTION_STRING` (`ConnectionStrings__SolarTracker`) | EF Core / SQLite connection string (`/data/solartracker.db` in the container). |
| `SOC_INTERFACE_MODE` (`SoCInterface__Mode`) | `Fake` (in-process simulator) or `SignalR` (dispatch through the hub). |
| `SOC_HUB_INVOKE_TIMEOUT_SECONDS` (`SoCInterface__HubInvokeTimeoutSeconds`) | Per hub invoke/send timeout in SignalR mode (default `45`, range `5`–`59`). |
| `BACKGROUND_PANEL_WORK_MAX_CONCURRENT` (`BackgroundPanelWork__MaxConcurrentPanels`) | Parallel panel work per optimizer/capture cycle (default `4`, range `1`–`32`). |
| `DATA_PROTECTION_KEY_DIRECTORY` (`DataProtection__KeyDirectory`) | Data Protection key ring for issued pairing tokens at rest (default `/data/dataprotection-keys` on the data volume). |

Local development secrets use the .NET User Secrets store keyed by the
`UserSecretsId` in `SolarTracker.Api.csproj`. Logging paths and migration
workflows are described in [operations.md](operations.md).

## Build, run, test

```bash
dotnet build SolarTracker.Backend/SolarTracker.slnx -c Debug
dotnet run   --project SolarTracker.Backend/SolarTracker.Api
dotnet test  SolarTracker.Backend/SolarTracker.Tests/SolarTracker.Tests.csproj -c Debug
docker compose build backend
```

Standalone `dotnet run` uses
`SolarTracker.Api/Properties/launchSettings.json` and binds the HTTP profile to
`http://localhost:8080`, matching the local Frontend `dev:standalone` script.

The Docker build uses the repository root as context so the restore and publish
stages can include both `SolarTracker.Backend/` and the shared
`SolarTracker.Contracts/` project referenced by the backend projects.
