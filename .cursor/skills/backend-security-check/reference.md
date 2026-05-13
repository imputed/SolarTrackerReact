# Reference: external sources and SolarTracker mapping

## OWASP

- API Security Top 10 (2023): https://owasp.org/API-Security/editions/2023/en/0x11-t10/
  - API1 BOLA - Object-level auth
  - API2 Broken Authentication
  - API3 Broken Object Property Level Authorization
  - API4 Unrestricted Resource Consumption (DoS/DDoS surface)
  - API5 Broken Function Level Authorization
  - API6 Unrestricted Access to Sensitive Business Flows
  - API7 Server Side Request Forgery
  - API8 Security Misconfiguration
  - API9 Improper Inventory Management
  - API10 Unsafe Consumption of APIs
- ASVS v4.0.3: https://owasp.org/www-project-application-security-verification-standard/
- Cheat Sheets:
  - REST Security: https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html
  - Denial of Service: https://cheatsheetseries.owasp.org/cheatsheets/Denial_of_Service_Cheat_Sheet.html
  - Authentication: https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html
  - Authorization: https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html
  - Logging: https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html

## Microsoft / .NET

- ASP.NET Core security overview: https://learn.microsoft.com/aspnet/core/security/
- Rate limiting middleware: https://learn.microsoft.com/aspnet/core/performance/rate-limit
- Data protection: https://learn.microsoft.com/aspnet/core/security/data-protection/introduction
- HSTS / HTTPS: https://learn.microsoft.com/aspnet/core/security/enforcing-ssl
- SignalR security: https://learn.microsoft.com/aspnet/core/signalr/security
- Threats and vulnerable packages: `dotnet list package --vulnerable --include-transitive`

## DDoS posture for self-hosted ASP.NET Core

L3/L4 volumetric attacks cannot be fully mitigated inside the application. Document the delegation:

- Edge layer (reverse proxy, cloud WAF, ISP scrubbing) absorbs volumetric traffic.
- Kestrel / Nginx in front sets connection and request limits.
- ASP.NET Core rate limiter caps per-route per-identity throughput.
- Application validators reject pathological requests early (analyze depth, take, payload size).

## SolarTracker rule mapping

| Concern | Rule |
|---------|------|
| Secrets | `.cursor/rules/06-security-and-secrets.mdc` |
| Logging hygiene | `.cursor/rules/07-observability.mdc` |
| Container hardening | `.cursor/rules/03-containerization.mdc`, `SolarTracker.Backend/.cursor/rules/15-backend-dockerfile.mdc` |
| Compose wiring | `.cursor/rules/04-compose-orchestration.mdc` |
| Error shape (no stack traces) | `.cursor/rules/02-api-contract.mdc`, `SolarTracker.Backend/.cursor/rules/30-layer-presentation.mdc` |
| Analyze input limits | `SolarTracker.Backend/.cursor/rules/20-analysis-filtering.mdc` |
| EF read discipline | `SolarTracker.Backend/.cursor/rules/13-layer-infrastructure-queryhandlers.mdc` |
