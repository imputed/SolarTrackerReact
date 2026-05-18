# SolarTracker Backend

.NET 10 Minimal API plus EF Core (SQLite) plus SignalR. The backend owns the
HTTP API for the Frontend, the realtime hub for the SoC devices, the persisted
solar-tracking domain, and the background loops that drive automatic
optimization and paired tilt/current capture.

## Runtime Model

- Single ASP.NET Core process, runs in Docker as part of `docker compose up`.
- Listens on container port `8080`; the host port is `BACKEND_PORT` from
  `.env`.
- HTTP API at `/api/v1/...`. JSON only.
- SignalR Hub at `/hubs/soc-interface`. WebSockets, bearer-token authenticated
  per SoC device.
- Health probe at `GET /health` (`200 OK` when the process is ready).
- OpenAPI metadata + Scalar reference under `/scalar/v1`, but only in the
  `Development` environment.
- Migrations run on startup (`Database.MigrateAsync`). The SQLite file lives on
  the named volume `solartracker_data` (`/data/solartracker.db` inside the
  container).

## Project Layout

| Project                       | Responsibility                                                                                 |
| ----------------------------- | ---------------------------------------------------------------------------------------------- |
| `SolarTracker.Domain`         | Domain entities, value objects, hardware-port abstractions, domain services, error text catalog. |
| `SolarTracker.Application`    | Use-case orchestration, DTOs, mappings, analyze contracts, realtime wire DTOs, logging messages. |
| `SolarTracker.Infrastructure` | EF Core persistence, repositories, query handlers, analyze translation, hardware fakes, background services. |
| `SolarTracker.Api`            | Minimal API endpoints, validation, SignalR hub, SoC-device bearer authentication, error handler, JSON serialization context. |
| `SolarTracker.IoC`            | Composition root: registers application services, infrastructure services, hosted services.    |
| `SolarTracker.Tests`          | xUnit unit + integration tests (the integration tests run the full host with a throwaway SQLite database). |

Dependency direction is strict: `Domain` -> none, `Application` -> `Domain`,
`Infrastructure` -> `Application` + `Domain`, `Api` -> `Application` + `Domain`,
`IoC` wires everything. EF Core is allowed only inside `Infrastructure`. GPIO
is not allowed anywhere; physical hardware lives in the SoC project.

## Domain Model

- `InstallationSite` (root location): name plus WGS84 coordinates, owns a
  collection of `SolarPanel`.
- `SolarPanel`: belongs to one `InstallationSite`, stores the paired SoC
  `SolarModuleGuid` plus the `HardwareConfigurationGuid`, and optionally carries
  - a `TiltMeasuringUnit` (one GPIO pin, reads `TiltMeasurement` in `0..90` deg),
  - a `CurrentMeasuringUnit` (one GPIO pin, reads milliamperes),
  - a collection of `LinearMotor` (two GPIO pins each, move-up + move-down).
- `SolarTrackingConfiguration` (per panel): position threshold in degrees,
  step duration, max adjustment steps, and the `Enabled` flag that toggles
  whether the optimisation loop touches this panel. Default threshold is `1`
  deg; `Enabled` defaults to `true`.
- `SolarOptimizationScheduleConfiguration` (singleton): polling interval in
  minutes for the optimization loop.
- `PanelInstrumentationSample`: append-only row capturing one paired tilt +
  current reading.
- `PanelInstrumentationCaptureScheduleConfiguration` (singleton): polling
  interval for the instrumentation capture loop.
- `SoCDevice`: one per installation site, persistent identity for the SoC
  worker; only the bearer-token hash is stored.

### GPIO Pin Uniqueness

`GpioPinUniquenessChecker` (Domain Service) plus
`IInstallationSiteGpioPinReader` (Application port, implemented in
Infrastructure) prevent two hardware components on the same
`InstallationSite` from claiming the same GPIO pin. The `LinearMotor`,
`TiltMeasuringUnit`, and `CurrentMeasuringUnit` services run the check before
persisting a create or update; a conflict surfaces as
`GpioPinAlreadyAssignedException`, which the Api layer maps to
`400 ValidationProblem` (`GpioPinConflictMapping`).

## HTTP API

All routes are versioned under `/api/v1/`. Error responses use RFC 7807
`application/problem+json` produced by `AddProblemDetails()` plus the
`GlobalExceptionHandler`. Analyze endpoints accept an explicit predicate tree
(`All` / `Any` / leaf with operator + typed operand), with `skip`, `take`
(`<= 100`), and an optional `sortBy`.

### Hardware Type Catalog (`/api/v1/hardware-types`)

| Method | Path | Purpose |
| ------ | ---- | ------- |
| `GET` | `/` | List the Frontend-facing hardware type catalog with id, display name, category, and description. |
| `GET` | `/api/v1/soc/hardware-types` | List the SoC-facing hardware type catalog with stable key, display name, category, and description. |

Initial catalog rows cover `MPU6050`, `INA219`, `TCA9548A`, and `L298N`. The
SoCInterface local configuration keeps using these stable type keys while the
Backend owns the central metadata presented to clients. Infrastructure row ids
are exposed only to the Frontend-facing catalog; the SoC-facing contract uses
the stable `Key` instead.

### Installation Sites (`/api/v1/installation-sites`)

| Method | Path                       | Purpose                                                                 |
| ------ | -------------------------- | ----------------------------------------------------------------------- |
| `POST` | `/analyze`                 | Filtered list with paging and sorting.                                  |
| `GET`  | `/{id}`                    | Single site with nested panels.                                         |
| `POST` | `/`                        | Create. Returns `201` with `Location` header.                           |
| `PUT`  | `/{id}`                    | Update (route id must equal body id).                                   |
| `DELETE` | `/{id}`                  | Cascade-deletes panels, motors, sensors.                                |

### Solar Panels (`/api/v1/solar-panels`)

Standard analyze + CRUD plus:

| Method | Path                              | Purpose                                                                                                            |
| ------ | --------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| `POST` | `/{id}/move-to-optimum`           | Triggers one optimisation pass for the panel. `204` on success, `404` if unknown, `409 Conflict` on validation/movement failure or when tracking is disabled. |
| `POST` | `/{id}/live-instrumentation`      | Triggers a fresh SoC measurement for the panel via `ReadPanelInstrumentation` and returns nullable tilt/current values plus `timestampUtc`; it does not read or persist `PanelInstrumentationSample` rows. Limited to one request per panel per second and returns `429 Too Many Requests` with `Retry-After` when exceeded. |
| `GET`  | `/{solarPanelId}/tracking-configuration` | Read the per-panel tracking configuration (threshold, step duration, max steps, `enabled`).                |
| `PUT`  | `/{solarPanelId}/tracking-configuration` | Upsert the per-panel tracking configuration. The `enabled` flag controls automatic optimisation per panel.  |

### Hardware Components

Hardware rows are created by SoC pairing. The public API keeps analyze, `GET`,
and `PUT` for display/edit workflows, but no longer exposes create or delete
routes for these component types:

- `/api/v1/linear-motors`
- `/api/v1/tilt-measuring-units`
- `/api/v1/current-measuring-units`

Linear motors additionally expose manual steering commands:

| Method | Path                       | Purpose |
| ------ | -------------------------- | ------- |
| `POST` | `/api/v1/linear-motors/{id}/move-up` | Sends `MoveUp` to the SoC for the motor's owning panel. `204` on success, `404` when the motor or panel is missing, `409` when no SoC is connected, and `429` with `Retry-After` when the one-command-per-second motor limit is exceeded. |
| `POST` | `/api/v1/linear-motors/{id}/move-down` | Sends `MoveDown` with the same response semantics and per-motor one-second rate limit. |
| `POST` | `/api/v1/linear-motors/{id}/stop` | Sends `Stop` for the motor. It is never rate-limited so safety stops can pass through during a cooldown. |

### Schedules and Samples

| Method | Path                                                | Purpose                                                                                          |
| ------ | --------------------------------------------------- | ------------------------------------------------------------------------------------------------ |
| `GET`  | `/api/v1/solar-optimization-schedule`               | Read the singleton optimization interval (minutes).                                              |
| `PUT`  | `/api/v1/solar-optimization-schedule`               | Update the optimization interval.                                                                |
| `GET`  | `/api/v1/panel-instrumentation-capture-schedule`    | Read the singleton instrumentation capture interval (minutes).                                   |
| `PUT`  | `/api/v1/panel-instrumentation-capture-schedule`    | Update the instrumentation capture interval.                                                     |
| `POST` | `/api/v1/panel-instrumentation-samples/analyze`     | Filtered, paged read over the append-only sample table (no `GET /{id}`, no list endpoint).       |

### SoC Devices (`/api/v1/soc-devices`)

| Method | Path        | Purpose                                                                                          |
| ------ | ----------- | ------------------------------------------------------------------------------------------------ |
| `GET`  | `/`         | List all devices (without tokens).                                                               |
| `GET`  | `/{id}`     | Single device (without token).                                                                   |
| `DELETE` | `/{id}`   | Revoke. The device cannot reconnect afterwards.                                                  |

Device provisioning happens exclusively through the pairing flow described below; there is no direct `POST /api/v1/soc-devices` endpoint.

### SoC Device Pairing (`/api/v1/soc-pairings`)

OAuth 2.0 Device Authorization Grant (RFC 8628) style flow. The SoC initiates pairing, the operator approves it through the frontend, and the SoC retrieves its token via polling.

| Method | Path                       | Auth      | Purpose                                                                                                          |
| ------ | -------------------------- | --------- | ---------------------------------------------------------------------------------------------------------------- |
| `POST` | `/start`                   | anonymous | SoC requests a new pairing with a hardware manifest (`hardwareConfigurationGuid`, one `solarModuleGuid` per module, sensor type/channel/address values, and motor pin values). Returns `deviceCode`, `userCode`, `formattedUserCode`, `verificationUri` (`/pairings`), `intervalSeconds` (5), `expiresInSeconds` (600). |
| `POST` | `/token`                   | anonymous | SoC polls with `{deviceCode}`. Response is always `200 OK` with `status` (`Pending` / `Approved` / `Expired` / `Denied`), the plaintext `token` on `Approved`, and the assigned `{solarPanelId, solarModuleGuid}` mappings. The backend consumes the approved pairing on first read. |
| `GET`  | `/pending`                 | anonymous | Frontend lists currently pending pairings (`userCode`, `formattedUserCode`, `createdAt`, `expiresAt`, `hardwareConfigurationGuid`, `solarModuleCount`). Approved/denied pairings are not listed. |
| `POST` | `/{userCode}/approve`      | anonymous | Frontend approves a pending pairing with `{installationSiteId, name}`. Creates the `SoCDevice`, creates or links `SolarPanel` rows by module GUID, applies hardware rows from the manifest, hashes the freshly generated token, and attaches the plaintext to the in-memory pairing entry so the SoC's next `/token` poll returns it. |
| `POST` | `/{userCode}/deny`         | anonymous | Frontend denies a pending pairing. The SoC's next `/token` poll returns `status = Denied` and the SoC restarts the flow. |

Pairing state lives in an in-memory `ISoCDevicePairingStore` (`InMemorySoCDevicePairingStore`) and retains the submitted manifest until approval. Pairings expire after 10 minutes regardless of status. When approving a request for a site that already has the same `HardwareConfigurationGuid`, existing motor/sensor row values are preserved for matching module GUIDs. If the configuration GUID differs, existing hardware entries under that site are replaced from the submitted SoC config. Sensor persistence intentionally stays on the minimal current schema; I2C bus/channel/address details remain in the SoC config and manifest validation rather than new database columns. Approved pairings whose token is never polled disappear with the TTL; the underlying `SoCDevice` then becomes orphaned and must be revoked by an operator. The pairing endpoints are intentionally anonymous today; tightening them is a tracked follow-up.

## Realtime Hub

- Path: `/hubs/soc-interface`, transport: WebSocket.
- Authentication: `[Authorize]` with the `SoCDevice` scheme.
  `SoCDeviceAuthenticationHandler` checks the bearer token against the stored
  hash and adds the device id and installation site id as claims.
  `SoCInterfaceHub` reads those claims via `SoCDevicePrincipalExtensions`;
  identifiers from method parameters are not trusted.
- `ISoCConnectionRegistry` is the authoritative map (`deviceId` -> connection,
  `installationSiteId` -> `deviceId`). The hub registers on `OnConnectedAsync`,
  unregisters on `OnDisconnectedAsync`. Displacements (same device reconnects,
  installation site reassigned to a new device) are logged as warnings via
  `ApiLog.SoCDeviceConnectionDisplaced` / `SoCDeviceInstallationSiteReassigned`.
- `SoCInterfaceHubMethods.Client.*` is the only place where hub-method names
  live; both sides reference the constants.

### Methods invoked on the SoC

| Method                    | Direction                              | Payload                                                          | Used by                                                                                |
| ------------------------- | -------------------------------------- | ---------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| `MoveUp`                  | Fire-and-forget (`SendAsync`)          | `LinearMotorHardwareRequest` with backend panel id, module GUID, and motor id | Manual UI steering.                                                                    |
| `MoveDown`                | Fire-and-forget                        | `LinearMotorHardwareRequest`                                     | Manual UI steering.                                                                    |
| `Stop`                    | Fire-and-forget                        | `LinearMotorHardwareRequest`                                     | Manual UI steering and automatic safety stop.                                          |
| `ReadTilt`                | Request/response (`InvokeAsync`)       | `SolarPanelHardwareRequest` with backend panel id and module GUID -> `TiltReadResponse` | Read-only tilt aggregation.                                                            |
| `ReadPanelInstrumentation` | Request/response                       | `ReadPanelInstrumentationRequest` -> `ReadPanelInstrumentationResponse` (`PanelInstrumentationSampleStatus`) | Background instrumentation capture and manual live measurement from the Frontend.       |
| `MovePanelToTarget`       | Request/response                       | `MovePanelToTargetRequest` -> `MovePanelToTargetResponse` (`PanelMoveOutcome`) | Closed-loop autonomous optimization. Returns the final tilt or a failure diagnostic.   |

The SoC does not invoke any server-side hub method today.

## Hardware Ports

The Application layer talks to hardware exclusively through
`SolarTracker.Domain.Abstractions`:

- `IPanelMovementExecutor.MoveToTargetAsync(SolarPanel, targetDegrees, ...)`
- `ISteeringCommandReceiver.MoveUpAsync / MoveDownAsync / StopAsync(installationSiteId, solarPanelId, solarModuleGuid, linearMotorId, ...)`
- `ITiltMeasuringUnitPositionReader.GetCurrentPositionAsync(installationSiteId, TiltMeasuringUnit, ...)`
- `IPanelInstrumentationReader.ReadAsync(SolarPanel, ...)`

Each port has two adapters wired by `AddSoCInterfacePorts(IConfiguration)`
based on `SoCInterface:Mode`:

- `Fake` (default, for development and CI): in-process adapters in
  `SolarTracker.Infrastructure/Hardware/`.
- `SignalR`: adapters in `SolarTracker.Api/Realtime/Adapters/` that dispatch
  through the hub via `IHubContext<SoCInterfaceHub>`. They resolve the target
  connection through `ISoCConnectionRegistry.GetConnectionIdByInstallationSite`
  and throw `SoCDeviceNotConnectedException` when no SoC is online.

Wire-contract violations from the SoC surface as `InvalidDataException` with
text taken from `SolarTracker.Api/Realtime/Adapters/SoCAdapterTextCatalog`.

## Background Services

- `SolarPanelOptimizationBackgroundService` (Infrastructure): every
  `SolarOptimizationScheduleConfiguration.IntervalMinutes`, queries
  `ISolarTrackingConfigurationRepository.ListEnabledSolarPanelIdsAsync` and
  fans out one `ISolarPanelService.OptimizeAsync(id, ...)` per panel. The
  domain method `SolarPanel.OptimizeAsync` first short-circuits to `Disabled`
  when the configuration is off, then validates and dispatches a single
  `IPanelMovementExecutor.MoveToTargetAsync`.
- `PanelInstrumentationCaptureBackgroundService` (Infrastructure): every
  `PanelInstrumentationCaptureScheduleConfiguration.IntervalMinutes`, iterates
  panels that have both a tilt and a current measuring unit, asks the
  `IPanelInstrumentationReader` for one paired sample, and persists complete
  samples via `IPanelInstrumentationSampleRepository`. Partial or unsupported
  reads are logged but not persisted.

Both hosted services are removed by the integration-test factory
(`SolarTrackerWebApplicationFactory.RemoveHostedService<T>`) so they never run
during tests.

## Security

- All HTTP routes today are unauthenticated. Authorization is enforced only on
  the SignalR hub. Adding global HTTP authorization is a tracked follow-up.
- Kestrel is hardened in `Program.cs`:
  - `MaxRequestBodySize = 128 KiB`
  - `MaxRequestHeadersTotalSize = 16 KiB`
  - `MaxConcurrentConnections = 200`
  - `MaxConcurrentUpgradedConnections = 50`
- SignalR is hardened in `RealtimeServiceCollectionExtensions.AddSoCInterfaceRealtime`:
  - `MaximumReceiveMessageSize = 32 KiB`
  - `StreamBufferCapacity = 5`
  - `HandshakeTimeout = 15s`
  - `KeepAliveInterval = 15s`
  - `ClientTimeoutInterval = 60s`
  - `EnableDetailedErrors = false`
- Browser-oriented headers (HSTS, CSP, `X-Frame-Options`, `Referrer-Policy`)
  are deliberately not emitted; the backend never serves HTML directly to a
  browser. See root rule `06-security-and-secrets` for the rationale.

## Configuration

The Backend reads configuration from `appsettings.json` plus environment
variables. The variables used in `docker compose`:

| Variable                                                 | Purpose                                                                                       |
| -------------------------------------------------------- | --------------------------------------------------------------------------------------------- |
| `ASPNETCORE_ENVIRONMENT`                                 | `Production` in containers, `Development` for local debugging.                                |
| `BACKEND_LOG_LEVEL` (`Logging__LogLevel__Default`)       | Default log level (`Trace` ... `Critical`).                                                   |
| `BACKEND_LOG_DIRECTORY` (`Logging__FileRetention__Directory`) | Directory the rolling log-file sink writes to. Must be a mounted named volume in containers (default `/var/log/solartracker`). |
| `BACKEND_LOG_RETENTION_DAYS` (`Logging__FileRetention__RetentionDays`) | Days of rolling daily log files to keep before the sink deletes them (default `7`, minimum `1`). |
| `BACKEND_CONNECTION_STRING` (`ConnectionStrings__SolarTracker`) | EF Core / SQLite connection string. `/data/solartracker.db` in the container.          |
| `SOC_INTERFACE_MODE` (`SoCInterface__Mode`)              | `Fake` (in-process simulator) or `SignalR` (dispatch through the hub).                        |

Local development secrets use the .NET User Secrets store keyed by the
`UserSecretsId` in `SolarTracker.Api.csproj`.

## Logging

All logging follows the source-generated `[LoggerMessage]` pattern in
`ApplicationLog`, `InfrastructureLog`, and `ApiLog`. `EventId` ranges:

| Range            | Owner                | Topic                                                  |
| ---------------- | -------------------- | ------------------------------------------------------ |
| `1000` - `1099`  | `ApplicationLog`     | CRUD plus retrieval events plus instrumentation samples plus SoC devices. |
| `2000` - `2099`  | `InfrastructureLog`  | Background-loop diagnostics, fake-adapter traces.      |
| `3000` - `3199`  | `ApiLog`             | Hub lifecycle (connect / disconnect / displacement).   |

Routine per-request noise stays at `Debug`. Validation failures are not logged
by default. No secrets, no full authorization headers, no request bodies that
may carry credentials.

### Rolling File Retention

Serilog runs alongside the default `ILogger` pipeline. Two sinks are configured:

- `Console` (stdout/stderr) — collected by the Docker logging driver as usual.
- `File` — rolling daily file `solartracker-YYYYMMDD.log` written to
  `Logging:FileRetention:Directory`.

Retention is enforced by the sink itself via `retainedFileCountLimit`, set from
`Logging:FileRetention:RetentionDays` (default `7`, minimum `1`). Files older
than the limit are deleted by Serilog when a new file is created; no ad-hoc
cleanup job is involved. The configuration is bound to
`LogFileRetentionOptions` and `ValidateOnStart` fails fast on invalid values.

In containers the directory **must** be a mounted named volume so files never
live inside the writable layer. `docker-compose.yml` ships
`solartracker_logs` mounted at `/var/log/solartracker`. The `Dockerfile`
creates that directory and `chown`s it to the non-root `APP_UID` before the
process starts.

#### Where the logs land

`Logging:FileRetention:Directory` is resolved through the standard ASP.NET
Core configuration chain. The effective path comes from the highest-priority
source that sets it:

| Layer (lowest to highest priority)                           | Resolved value                                |
| ------------------------------------------------------------ | --------------------------------------------- |
| `appsettings.json`                                           | `/var/log/solartracker` (container default)   |
| `appsettings.Development.json`                               | `./logs` (relative to the `SolarTracker.Api` working directory in `dotnet run`) |
| Environment variable `Logging__FileRetention__Directory`     | Overrides everything above                    |

In Docker Compose the env-var lane is wired via `BACKEND_LOG_DIRECTORY`
(default `/var/log/solartracker`) and is mounted to the named volume
`solartracker_logs`. In local development no environment variable is needed:
`dotnet run --project SolarTracker.Backend/SolarTracker.Api` writes to
`SolarTracker.Backend/SolarTracker.Api/logs/solartracker-<date>.log`. The
`logs/` directories are git-ignored across the repository.

## Build, Run, Test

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

The integration tests live under `SolarTracker.Tests/IntegrationTests/`. They
spin up the full `WebApplicationFactory<Program>` against a fresh SQLite
database, run migrations, exercise endpoints over the in-memory HTTP pipeline,
and tear down the database file when the collection completes. Hosted services
are disabled for these tests so the optimization and capture loops do not
interfere with the assertions.
