---
name: backend-security-check
description: >-
  Audits SolarTracker.Backend HTTP API surface, SignalR hub, ASP.NET Core
  middleware, authentication and authorization, EF Core data access, container
  runtime, secrets handling, and resource exhaustion (DoS/DDoS) defenses against
  OWASP API Security Top 10 (2023), OWASP ASVS, and Microsoft secure-coding
  guidance. Proactively reports findings with severity, evidence, OWASP
  mapping, and concrete remediation diffs. Use when reviewing backend security,
  hardening for production, preparing a release, investigating a suspected
  vulnerability, or asking for a DDoS/abuse mitigation review.
disable-model-invocation: true
---

# Backend security audit

Produce a structured security review of `SolarTracker.Backend` mapped to **OWASP API Security Top 10 (2023)** and aligned with **OWASP ASVS v4.0.3**. Be **proactive**: name concrete files, line numbers, and a remediation patch sketch for each finding. Stay consistent with `SolarTracker.Backend/.cursor/rules/` (especially `00-core-architecture`, `30-layer-presentation`, `15-backend-dockerfile`) and the monorepo rules `06-security-and-secrets`, `07-observability`.

## Authoritative sources

Cite or link these when explaining a finding:

- OWASP API Security Top 10 (2023): https://owasp.org/API-Security/editions/2023/en/0x11-t10/
- OWASP ASVS v4.0.3: https://owasp.org/www-project-application-security-verification-standard/
- OWASP Cheat Sheet Series (REST, Authentication, Authorization, Logging, Input Validation, DoS): https://cheatsheetseries.owasp.org/
- Microsoft ASP.NET Core security overview: https://learn.microsoft.com/aspnet/core/security/
- Microsoft rate-limiting middleware: https://learn.microsoft.com/aspnet/core/performance/rate-limit
- CIS Docker Benchmark and Microsoft container hardening guidance

If a referenced rule has changed, prefer the live OWASP/MS document over memorized snippets and quote the rule ID (for example `API1:2023`, `V4.1`, `MS-Learn link`).

## Audit workflow

Run the checks in order and report findings as you go. Stop early only if the project does not build.

1. **Inventory** the attack surface
   - HTTP routes under `/api/v1/...` (see `SolarTracker.Api/Endpoints/`).
   - SignalR hub `/hubs/soc-interface` and its method names in `SolarTracker.Application/Realtime/SoCInterfaceHubMethods.cs`.
   - Background services (`AddHostedService<...>`).
   - External I/O: SQLite file path, GPIO bridges via SoC, outbound HTTP if any.
2. **Read** `Program.cs`, `*ServiceCollectionExtensions.cs`, every `*Endpoints.cs` / `*Handlers.cs`, hub class(es), `GlobalExceptionHandler`, validators, and the `Dockerfile` + `docker-compose.yml` for runtime topology.
3. **Score** each finding **Critical / High / Medium / Low / Info** with OWASP mapping and an explicit fix.
4. **Propose** unified-diff-style snippets or pointed edits; do not apply edits unless the user asks.

## Check matrix

Use this matrix as the audit checklist. For each row produce one of: `OK`, `Finding (severity)`, or `N/A (reason)`.

### Authentication and identity (API2:2023, API8:2023, ASVS V2/V3)

- Every non-`/health`, non-`/openapi`, non-`/scalar` endpoint requires authentication or is documented as anonymous.
- SignalR hub endpoints enforce `[Authorize]` with the SoC device bearer scheme.
- Tokens are validated (issuer/audience/signature/expiry/clock skew) where applicable; bearer tokens are not logged.
- Device tokens minted in `POST /api/v1/soc-devices` are returned once and stored hashed (see `SoCDevice` flow); never logged.

### Authorization and access control (API1:2023, API3:2023, API5:2023, ASVS V4)

- Object-level authorization on every `{id}` route; tenant/site scoping enforced server-side.
- Function-level authorization checks for admin-only or device-only flows.
- BFF/Frontend cannot bypass server-side policies (defense in depth, even though the BFF is the trust boundary).
- Mass assignment safe: DTOs are explicit; do not bind directly to EF entities.

### Input validation and request size (API6:2023, API9:2023, ASVS V5)

- FluentValidation runs before any persistence call; analyze validators enforce `take ≤ 100`, max nesting, max leaves, allowed operators per field type.
- `JsonSerializerOptions` use the source-generated context, with strict property handling.
- Request body limits configured (`KestrelServerOptions.Limits.MaxRequestBodySize`, multipart limits if used).
- IDs/paths validated as integers/GUIDs; never echo raw exception messages or stack traces.

### Error handling and information disclosure (API8:2023, API10:2023, ASVS V7)

- `AddProblemDetails()` + centralized exception handler emit RFC 7807 only; no stack traces.
- `app.Environment.IsDevelopment()` gates `MapOpenApi()` / `MapScalarApiReference()`.
- No secrets, no DB connection strings, no PII in logs (`06-security-and-secrets`, `07-observability`).

### Transport and headers (API8:2023, ASVS V14)

- `UseHttpsRedirection()` matches the deployment topology rule; HSTS is enabled in production when terminating TLS in-process.
- Strict security headers (`X-Content-Type-Options`, `Referrer-Policy`, `Content-Security-Policy` if HTML, `Cache-Control: no-store` on sensitive responses).
- CORS is either disabled (BFF-only) or scoped to known origins; never `AllowAnyOrigin` with credentials.

### Resource exhaustion / DoS / DDoS (API4:2023, ASVS V11)

- ASP.NET Core **rate limiter** (`AddRateLimiter`) configured per endpoint class: fixed/sliding window for unauthenticated probes, token bucket for authenticated calls. Verify defaults using `Microsoft.AspNetCore.RateLimiting`.
- Concurrency limits and request queue sized for the Pi/edge form factor.
- Analyze endpoints enforce `take`, max joins, max nesting; reject pathological filter trees early.
- Long-running endpoints support `CancellationToken` end-to-end.
- SignalR hub: bounded buffers (`MaximumReceiveMessageSize`, `StreamBufferCapacity`); per-connection invocation rate.
- Background services use backoff on transient failures; no unbounded `while(true)` retries.
- Application-level **DDoS posture is documented**: the application protects against L7 abuse, but volumetric L3/L4 attacks must be mitigated upstream (reverse proxy, cloud WAF, edge rate limiting); this delegation is explicit.

### Data and EF Core (API3:2023, API6:2023, ASVS V5/V8)

- No raw SQL string concatenation; LINQ or parameterized `FromSql`.
- `AsNoTracking()` on read paths (already enforced by rule `13`).
- Aggregate read endpoints use whitelisted fields (rule `20-analysis-filtering`).
- Sensitive fields are not serialized accidentally (audit `Json*Context`).

### Logging and observability (API9:2023, ASVS V7/V8)

- Source-generated logging only; no `Console.WriteLine`/raw `Debug.WriteLine` (rule `41-high-performance-logging`).
- Authentication failures, authorization denials, validation rejections, and rate-limit hits emit structured events.
- No secrets, tokens, or request bodies with credentials in logs.

### Configuration and secrets (rule `06-security-and-secrets`)

- No secrets in repo; `.env` ignored; container reads env vars only.
- User-Secrets in development only (`UserSecretsId`).
- Connection strings come from `ConnectionStrings__SolarTracker`.

### Container and supply chain (rules `03-containerization`, `15-backend-dockerfile`)

- Multi-stage Dockerfile; runtime image is `aspnet:10.0-alpine`, pinned by major.minor; runs as non-root; healthcheck wired.
- No build tooling in runtime image; `.dockerignore` excludes `bin/`, `obj/`, `*.user`, `.git/`, secrets.
- Dependencies pinned through `Directory.Packages.props` and `package-lock.json`; suggest periodic `dotnet list package --vulnerable --include-transitive`.

### SignalR hub specifics (API1/API3/API4)

- Connection requires authenticated SoC device; connection registry rejects duplicate registrations cleanly.
- Hub method names referenced only via `SoCInterfaceHubMethods.*` constants.
- Server-invoked methods enforce payload validation and authorization on the target installation site.
- Cancellation tokens flow into adapters; no fire-and-forget without timeout.

## Report format

Emit one Markdown report. Group by severity descending. For each finding:

```markdown
### [Critical] API4:2023 - No rate limiting on `/api/v1/soc-devices`

**Files:** `SolarTracker.Api/Program.cs:14-28`, `Endpoints/SoCDevices/SoCDeviceEndpoints.cs:…`
**Evidence:** `AddRateLimiter` is not registered; endpoint accepts unauthenticated POST.
**OWASP:** API4:2023 Unrestricted Resource Consumption; ASVS V11.1.2.
**Risk:** Token-issuance DoS, brute force, infrastructure spend.
**Fix sketch:**
- Add fixed-window limiter (e.g. 10/min/IP) and partition by `RemoteIpAddress`.
- Document upstream WAF/proxy as the layer for L3/L4 volumetric DDoS.
**Effort:** S.
```

End the report with a **Posture summary** table:

| Area | Status | Notes |
|------|--------|-------|
| AuthN | OK / Gap | … |
| AuthZ | OK / Gap | … |
| Rate limiting | Gap | Add `AddRateLimiter`. |
| TLS / headers | … | … |
| DoS/DDoS | Partial | Mitigated upstream; in-app limits missing. |
| Logging | OK | … |
| Container | OK | … |
| Dependencies | … | run `dotnet list package --vulnerable`. |

## Proactive hints

Even when a finding is `Info`, surface improvements like:

- Add `dotnet list package --vulnerable --include-transitive` to CI; fail on `High` severity advisories.
- Add `Microsoft.AspNetCore.RateLimiting` and a default policy in `Program.cs`.
- Add `app.UseHsts()` and security headers middleware in production.
- Add per-endpoint cancellation and request-size limits.
- Recommend a CI step that runs OWASP `dotnet-retire` or `dotnet outdated`.

## Do not

- Do not auto-apply edits.
- Do not invent unverified CVEs or rule IDs; if unsure, mark **Unverified** and cite the OWASP page to read.
- Do not log or echo any value that looks like a secret/token/connection string discovered during the audit.

## Optional deeper reading

If you need to dig into transport-only or operational topics, see `reference.md` for curated OWASP/Microsoft links and the SolarTracker rule mapping.

## Example invocation (Cursor)

**English**

```text
@backend-security-check

Audit the backend for OWASP API Top 10 with emphasis on rate limiting and
DDoS posture. Read Program.cs, all *Endpoints.cs, SoCInterfaceHub, and the
Dockerfile. Output a severity-ordered report with file:line evidence and
remediation snippets.
```

**Deutsch**

```text
@backend-security-check

Backend nach OWASP API Top 10 prüfen, Schwerpunkt Rate-Limiting und
DDoS-Schutz. Bitte Program.cs, alle Endpoint-Dateien, SoCInterfaceHub und
das Dockerfile berücksichtigen. Bericht nach Schweregrad mit Datei:Zeile
und Korrekturvorschlägen.
```

Without `@`: open the Skills panel, enable **backend-security-check**, then send the same prompt.
