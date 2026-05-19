# Backend layering

The backend solution enforces a strict dependency direction. This document
summarises where code belongs, with emphasis on the boundary between
`SolarTracker.Api` and `SolarTracker.Application`.

## Project responsibilities

| Project | Owns |
| ------- | ---- |
| `SolarTracker.Domain` | Entities, value objects, domain ports (`IPanelMovementExecutor`, …), domain rules. No framework references beyond the BCL. |
| `SolarTracker.Application` | Use-case services, DTOs, application contracts (query handlers, repositories, rate limiters), mappings, realtime wire DTOs. No HTTP, EF Core, or SignalR types. |
| `SolarTracker.Infrastructure` | EF Core, repositories, query-handler implementations, hardware fakes, background services. |
| `SolarTracker.Api` | Minimal API endpoints, FluentValidation, SignalR hub, authentication handlers, JSON source context, exception handler, **presentation adapters**. |
| `SolarTracker.IoC` | Composition root: registers Application and Infrastructure implementations. |

Dependency flow: `Domain` ← `Application` ← `Infrastructure` / `Api` ← `IoC`.

## Api vs Application

### Api must not define interfaces

`SolarTracker.Api` must not declare new `interface` types. Contracts consumed
across layers belong in `SolarTracker.Application` (or `SolarTracker.Domain` for
hardware and domain ports).

### Api must not host application-style implementations

Do not place service- or repository-style implementations of application
contracts in `SolarTracker.Api`. Examples that belong in `Application` (with DI
registration in `SolarTracker.IoC`):

- Per-panel HTTP rate limiters (`ILinearMotorCommandRateLimiter`,
  `ILivePanelInstrumentationRateLimiter`) and their in-memory implementations.

Use-case orchestration, validators, and mappings stay in `Application`;
persistence implementations stay in `Infrastructure`.

### Allowed in Api (presentation boundary)

The Api project **may** contain thin types that adapt external transport to
ports defined elsewhere:

- **SignalR adapters** under `Realtime/Adapters/` implementing domain ports
  (`IPanelMovementExecutor`, `ISteeringCommandReceiver`, …) by dispatching hub
  calls. See [realtime.md](realtime.md).
- **`SoCConnectionRegistry`** implementing `ISoCConnectionRegistry` (connection
  id ↔ device/site mapping for the hub).
- **Framework hooks** such as `GlobalExceptionHandler` (`IExceptionHandler`),
  authentication handlers, and endpoint/hub registration extensions.

These types reference Application/Domain abstractions but must not introduce
new business contracts or persistence logic.

### Registration

- Application services and rate limiters: `AddSolarApplication()` in
  `SolarTracker.IoC`.
- Repositories, query handlers, fakes, background work:
  `AddSolarInfrastructure()`.
- SignalR hub, connection registry, port mode switch (`Fake` / `SignalR`):
  `AddSoCInterfaceRealtime()` / `AddSoCInterfacePorts()` in `SolarTracker.Api`.

## Enum placement

Each Backend **csproj** owns exactly one folder for enum definitions. Do not scatter
enums under feature folders (`ValueObjects/`, `Authentication/`, `Analysis/…`, etc.).

| Project | Enum folder | Namespace |
| ------- | ----------- | --------- |
| `SolarTracker.Domain` | `SolarTracker.Domain/Enums/` | `SolarTracker.Domain.Enums` |
| `SolarTracker.Application` | `SolarTracker.Application/Enums/` | `SolarTracker.Application.Enums` |
| `SolarTracker.Api` | *(none)* | Api must not define enums; place new enums in Domain or Application |
| `SolarTracker.Infrastructure` | *(none)* | No project-local enums |
| `SolarTracker.IoC` | *(none)* | No project-local enums |

- One enum per file; namespace must match the `Enums/` folder.
- Shared Backend↔SoC wire enums stay in `SolarTracker.Contracts/SolarTracker.SoCContracts/`
  under `Realtime/Contracts/Enums/` (and pairing DTO enums under `Pairing/` until consolidated).

### `SoCInterfaceMode` (Backend)

`SoCInterfaceMode` (`Fake`, `SignalR`) lives in `SolarTracker.Application/Enums/` and is bound
via `SoCInterfaceOptions` in the Api project. It selects in-process fakes vs SignalR hardware
adapters on the server. This is **not** the same type as the SoC worker’s homonymous enum (see
[SoCInterface README](../SoCInterface/README.md)).

## Related documentation

- [README.md](README.md) — project table and build commands
- [api.md](api.md) — HTTP routes
- [realtime.md](realtime.md) — hub and hardware adapters
- [domain.md](domain.md) — domain model and ports
- [operations.md](operations.md) — logging, migrations, tests

Cursor rules: `SolarTracker.Backend/.cursor/rules/00-core-architecture.mdc`,
`22-api-no-interfaces.mdc`, `23-enum-placement.mdc`, `30-layer-presentation.mdc`.
