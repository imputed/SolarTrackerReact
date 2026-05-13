---
name: backend-analyze-endpoint
description: >-
  Guides adding a new SolarTracker.Backend POST /api/v1/.../analyze endpoint with
  Application analyze model, Infrastructure EF pipeline, query handler, optional
  repository, validation, IoC, and tests per layered rules. Use when adding
  analyze-only HTTP APIs, new read/query resources, or extending the analyze
  pattern in SolarTracker.Backend.
disable-model-invocation: true
---

# Backend: analyze endpoint + query pipeline

Follow `SolarTracker.Backend/.cursor/rules/` layers **00**, **10**, **12**, **13**, **20**, **30**, and monorepo **`.cursor/rules/02-api-contract.mdc`** when the HTTP contract is exposed to the Frontend.

## Preconditions

- Confirm whether the feature needs **new persisted tables** (Domain + EF + migration) or only reads over existing data.
- Confirm whether **write** APIs (`POST`/`PUT`/`DELETE`) are required; this skill focuses on **`POST …/analyze`** plus optional write-side repository for other flows—not `AnalyzeAsync` on a service.

## Checklist (order matters)

1. **Domain** (`SolarTracker.Domain/`): entities/value objects only when the model or persistence needs them.
2. **Application / Analysis** (`SolarTracker.Application/Analysis/<Feature>/`): dedicated `*AnalyzeRequest`, field enum, node types, **scalar field whitelist** (no navigation filters unless a rule explicitly allows them).
3. **Application / interfaces**: `I…QueryHandler` with `AnalyzeAsync(<Feature>AnalyzeRequest, CancellationToken)` returning domain entities or DTOs as already established in the codebase.
4. **Application / DTOs + mapping**: API-facing DTOs and mapping to/from domain (no business logic in DTOs; validation in FluentValidation).
5. **Infrastructure / Persistence** (if new storage): `*Db` row type, `IEntityTypeConfiguration`, persistence mapping, `DbSet` on `SolarTrackerDbContext`, **EF migration**.
6. **Infrastructure / Repository** (if writes or targeted reads exist): `AddAsync` / `UpdateAsync` / `DeleteAsync` and narrow reads as needed—**do not** add `GetByIdAsync`, `ListAsync`, or `AnalyzeAsync` on repositories.
7. **Infrastructure / Analysis**: `*AnalyzeQueryable` / expression builder; **EF-translatable** filters, sort, skip, take; execute in the database.
8. **Infrastructure / QueryHandlers**: implement `I…QueryHandler`; use `AsNoTracking()`; map persistence rows to domain. **Avoid namespace collisions** with domain type names (e.g. use a folder/namespace suffix like `…Queries` instead of naming the folder exactly like the domain entity).
9. **Api / Endpoints**: `*Endpoints.cs` + `*Handlers.cs` under `SolarTracker.Api/Endpoints/<Feature>/`; group route `/api/v1/…`; `MapPost("/analyze", …)` with `TypedResults` / `Results<…>`.
10. **Api / Validation**: `SolarTracker.Api/Validation/Analyze/` validator for the analyze request; enforce **take ≤ 100**, nesting/leaf limits, operators, and operand rules (see `AnalyzeOperatorRules` and existing validators).
11. **ApiEndpointRegistration**: register the new endpoint group.
12. **IoC** (`SolarTracker.IoC/`): register scoped repository (if any) and scoped query handler in the correct extension method (`InfrastructureDependencyInjection` for infra implementations).
13. **Tests**: integration test for `POST /api/v1/…/analyze`; unit tests for expression builder / validator where risk warrants it.
14. **Cross-repo**: if browser or BFF consumers need the new routes or JSON shape, update Frontend schemas and callers in the **same** change set per `02-api-contract.mdc`.

## Do not

- Put `AnalyzeAsync` on **application services** or **repositories** (presentation uses query handlers for analyze; services own CRUD-style orchestration).
- Put EF Core usage, `DbContext`, or persistence entities outside **Infrastructure**.
- Put business orchestration inside query handlers beyond shaping the query.

## Reference implementation in-repo

For a full vertical slice (analyze + optional schedule service + persistence), read the paths listed in [reference.md](reference.md).

## Example invocation (Cursor)

**English**

```text
@backend-analyze-endpoint

Add POST /api/v1/widget-readings/analyze for stored WidgetReading rows:
whitelist fields RecordedAtUtc, Value; default sort by RecordedAtUtc desc;
integration test with empty result and one seeded row.
```

**Deutsch**

```text
@backend-analyze-endpoint

Neuer Endpunkt POST /api/v1/messwerte/analyze für Messwerte-Tabelle:
Felder Zeitstempel und Wert; Sortierung standard absteigend nach Zeit;
Integrationstest mit leerer Antwort und einem Seed-Datensatz.
```

**Without @-mention:** open the Skills panel, select **backend-analyze-endpoint**, then send the same task text so the skill loads for that turn.

Shortcut: type `@` in chat, pick **backend-analyze-endpoint**, append requirements on a new line or same message.
