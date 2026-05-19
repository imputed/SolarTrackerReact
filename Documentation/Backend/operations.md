# Backend operations

Background work, security limits, logging, and database migrations for
`SolarTracker.Backend`. Entry point and configuration summary:
[README.md](README.md).

## Background services

- `SolarPanelOptimizationBackgroundService` (Infrastructure): every
  `SolarOptimizationScheduleConfiguration.IntervalMinutes`, queries
  `ISolarTrackingConfigurationRepository.ListEnabledSolarPanelIdsAsync` and
  fans out one `ISolarPanelService.OptimizeAsync(id, ...)` per panel through
  `BackgroundPanelWorkRunner` (bounded parallelism, default four concurrent
  panels). Each panel runs in its own DI scope so no `DbContext` is shared. The
  domain method `SolarPanel.OptimizeAsync` first short-circuits to `Disabled`
  when the configuration is off, then validates and dispatches a single
  `IPanelMovementExecutor.MoveToTargetAsync`.
- `PanelInstrumentationCaptureBackgroundService` (Infrastructure): every
  `PanelInstrumentationCaptureScheduleConfiguration.IntervalMinutes`, captures
  panels that have both a tilt and a current measuring unit through the same
  runner and scope-per-panel pattern, asks the `IPanelInstrumentationReader` for
  one paired sample, and persists complete samples via
  `IPanelInstrumentationSampleRepository`. Partial or unsupported reads are
  logged but not persisted.
- `InstallationSite.GetPosition` issues tilt reads for all panels on the site
  in parallel via `Task.WhenAll` (one hub round-trip per panel).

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
  browser. See repository rule `06-security-and-secrets` for the rationale.

## Logging

All logging follows the source-generated `[LoggerMessage]` pattern in
`ApplicationLog`, `InfrastructureLog`, and `ApiLog`. `EventId` ranges:

| Range | Owner | Topic |
| ----- | ----- | ----- |
| `1000` - `1099` | `ApplicationLog` | CRUD plus retrieval events plus instrumentation samples plus SoC devices. |
| `2000` - `2099` | `InfrastructureLog` | Background-loop diagnostics, fake-adapter traces. |
| `3000` - `3199` | `ApiLog` | Hub lifecycle (connect / disconnect / displacement). |
| `3200` - `3202` | `RealtimeLog` | SignalR hub invoke/dispatch payloads (`Debug`). |

Routine per-request noise stays at `Debug`. Validation failures are not logged
by default. No secrets, no full authorization headers, no request bodies that
may carry credentials.

### Rolling file retention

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

| Layer (lowest to highest priority) | Resolved value |
| ---------------------------------- | -------------- |
| `appsettings.json` | `/var/log/solartracker` (container default) |
| `appsettings.Development.json` | `./logs` (relative to the `SolarTracker.Api` working directory in `dotnet run`) |
| Environment variable `Logging__FileRetention__Directory` | Overrides everything above |

In Docker Compose the env-var lane is wired via `BACKEND_LOG_DIRECTORY`
(default `/var/log/solartracker`) and is mounted to the named volume
`solartracker_logs`. In local development no environment variable is needed:
`dotnet run --project SolarTracker.Backend/SolarTracker.Api` writes to
`SolarTracker.Backend/SolarTracker.Api/logs/solartracker-<date>.log`. The
`logs/` directories are git-ignored across the repository.

## Database migrations

The repository ships one EF Core migration that creates the full schema from an
empty SQLite database. Regenerate it only when the EF model changes:

```bash
cd SolarTracker.Backend
dotnet tool restore
dotnet ef migrations add InitialCreate \
  --project SolarTracker.Infrastructure/SolarTracker.Infrastructure.csproj \
  --startup-project SolarTracker.Api/SolarTracker.Api.csproj
```

Remove the previous migration files first if you are replacing the history.
Apply locally against a file DSN:

```bash
dotnet ef database update \
  --project SolarTracker.Infrastructure/SolarTracker.Infrastructure.csproj \
  --startup-project SolarTracker.Api/SolarTracker.Api.csproj \
  --connection "Data Source=./solartracker.db"
```

Production and Compose rely on `MigrateSolarTrackerDatabaseAsync()` during host
startup; wipe `solartracker_data` when the migration id changes.

### Test database strategy

- Service and repository integration tests use
  `SolarTracker.Tests/Common/Database/SqliteTestDbContextFactory`, which applies
  the `InitialCreate` migration via `MigrateAsync()` on an in-memory SQLite
  connection (same schema as production).
- API integration tests use `WebApplicationFactory<Program>` with environment
  `IntegrationTests`, a per-collection temp-file connection string, and
  `MigrateAsync()` on host startup. Each test resets data with `EnsureDeleted` +
  `MigrateAsync` while the host keeps running.
- Do not use `EnsureCreatedAsync()` in new tests; it can drift from the
  consolidated migration.

The integration tests live under `SolarTracker.Tests/IntegrationTests/`. API tests
spin up the full host against a fresh SQLite file, exercise endpoints over the
in-memory HTTP pipeline, and tear down the database file when the collection
completes. Hosted services are disabled for these tests so the optimization and
capture loops do not interfere with the assertions. Both background loops create
one DI scope per solar panel inside each cycle so no `DbContext` is shared across
parallel or sequential panel work items.
