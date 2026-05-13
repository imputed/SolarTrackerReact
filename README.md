# SolarTracker

Solartracking-Plattform aus zwei eigenstaendigen Sub-Projekten, die per
Docker Compose gemeinsam betrieben werden.

| Sub-Projekt | Stack                                                                                       | Pfad                                                |
| ----------- | ------------------------------------------------------------------------------------------- | --------------------------------------------------- |
| Backend     | .NET 10 Minimal API, EF Core (SQLite), FluentValidation, OpenAPI/Scalar                     | [SolarTracker.Backend/](SolarTracker.Backend/)      |
| Frontend    | Next.js 16 (App Router) + React 19 + TypeScript (strict), Tailwind + shadcn, TanStack Query | [SolarTracker.Frontend/](SolarTracker.Frontend/)    |

## Voraussetzungen

- Docker Engine 24 oder neuer
- Docker Compose v2 (`docker compose ...`, nicht das alte `docker-compose`)
- Node.js 24 LTS, falls das Frontend ausserhalb von Docker entwickelt wird

## Schnellstart

```bash
cp .env.example .env
docker compose up -d --build
```

Beim ersten Start werden beide Images gebaut, die SQLite-Datenbank im
benannten Volume `solartracker_data` angelegt und die EF-Core-Migrationen
beim Hochfahren des Backends ausgefuehrt.

## Ports und URLs

Die folgenden Ports werden ueber die `.env` konfiguriert (Defaults in Klammern):

| Service     | Host-Port              | URL                                            |
| ----------- | ---------------------- | ---------------------------------------------- |
| Frontend    | `FRONTEND_PORT` (3000) | <http://localhost:3000>                        |
| Backend     | `BACKEND_PORT` (8080)  | <http://localhost:8080>                        |
| API-Doku    | `BACKEND_PORT` (8080)  | <http://localhost:8080/scalar/v1> (nur in Dev) |
| Health BE   | `BACKEND_PORT` (8080)  | <http://localhost:8080/health>                 |
| Health FE   | `FRONTEND_PORT` (3000) | <http://localhost:3000/healthz>                |

## Architektur

```mermaid
flowchart LR
    Browser["Browser
    React 19 Client Components
    TanStack Query, Axios"]

    subgraph Frontend["Frontend - Next.js 16 Container<br/>Node 24 LTS, Port 8080"]
        RSC["Server Components<br/>Server Actions"]
        BFF["Route Handler<br/>app/api/v1/[...path]"]
        Health["app/healthz"]
    end

    subgraph Backend["Backend - .NET 10 Container<br/>ASP.NET Core, Port 8080"]
        API["Minimal API<br/>/api/v1/*"]
        DB[("SQLite<br/>/data Volume")]
    end

    Browser -- "/api/v1/* same origin" --> BFF
    Browser -- "HTML / RSC payload" --> RSC
    RSC -- "server-side fetch<br/>API_BASE_URL/api/v1/*" --> API
    BFF -- "proxied fetch<br/>API_BASE_URL/api/v1/*" --> API
    API --> DB
```

Die Architektur folgt einer strikten Trennung: das **Frontend** ist die
einzige oeffentlich erreichbare Komponente, das **Backend** ist ausschliesslich
ueber das interne Docker-Netzwerk erreichbar.

### Frontend (Next.js)

- Die App nutzt den **App Router** (`SolarTracker.Frontend/app/`). Routen werden ueber Dateien definiert; ein gemeinsames Root-Layout in `app/layout.tsx` haengt die Sidebar und den `QueryClientProvider` ein.
- **Server Components** (Standard in `app/`) holen ihre Daten ueber den serverseitigen Fetcher `backendFetch` aus `src/lib/server-api.ts`. Dieser Pfad verlaesst die Frontend-Maschine nie und nutzt die nur serverseitig verfuegbare Variable `API_BASE_URL`.
- **Client Components** (markiert mit `"use client"`, leben in `src/views/`, `src/features/`, `src/components/`) verwenden TanStack Query gegen den **gleichen Origin** unter dem Praefix `/api/v1/...`.
- Diese Aufrufe schlaegt der Next.js-Server an die **BFF-Route** `app/api/v1/[...path]/route.ts` weiter, die alle Methoden (GET/POST/PUT/PATCH/DELETE/HEAD/OPTIONS) transparent an `${API_BASE_URL}/api/v1/...` weiterleitet.

### Backend (.NET 10 Minimal API)

- Stellt die fachliche API unter `/api/v1/...` bereit und ist intern via Service-Namen `backend:8080` erreichbar.
- Persistenz erfolgt in SQLite auf dem benannten Volume `solartracker_data`; Migrationen laufen beim Container-Start (`Database.MigrateAsync`).
- RFC 7807 (`application/problem+json`) ist das einheitliche Fehlerformat; das Frontend mappt `ProblemDetails.errors` auf Formularfelder.

### Datenfluss im Detail

| Szenario                              | Pfad im Browser                  | Pfad im Frontend-Server                                | Endpunkt am Backend                |
| ------------------------------------- | -------------------------------- | ------------------------------------------------------ | ---------------------------------- |
| Dashboard (RSC)                       | nur HTML/RSC-Payload             | `backendFetch` -> direktes `fetch`                     | `GET /api/v1/solar-optimization-schedule/` |
| Liste/Details, Forms (Client)         | `axios` gegen `/api/v1/...`      | `app/api/v1/[...path]/route.ts` proxied via `fetch`    | `GET|POST|PUT|DELETE /api/v1/...`  |
| Healthcheck Frontend (Docker)         | `wget http://localhost:8080/healthz` | `app/healthz/route.ts` antwortet `200 OK`         | -                                  |
| Healthcheck Backend (Docker)          | -                                | -                                                      | `GET /health`                      |

### Sicherheits- und Trust-Boundaries

- `API_BASE_URL` ist server-only. Wird die Variable jemals mit `NEXT_PUBLIC_` praefixiert, leakt sie in den Browser-Bundle und untergraebt die BFF-Trennung.
- Die BFF leitet Backend-Antworten unveraendert weiter (Statuscode, `Content-Type`, Body). Sie erfindet keine eigenen Fehlerformate.
- Das Backend ist im Compose-Netz `solartracker_net` erreichbar; ein extern publizierter `BACKEND_PORT` ist ausschliesslich fuer lokale Debug- und API-Doku-Zwecke gedacht.

## Wichtige Kommandos

```bash
docker compose up -d --build      # Bauen + starten (Detached)
docker compose logs -f            # Logs aller Services
docker compose ps                 # Status aller Container
docker compose restart backend    # Einzelnen Service neu starten
docker compose down               # Stoppen, Container entfernen, Volume bleibt
docker compose down -v            # Stoppen UND Datenbank-Volume loeschen
```

## Konfiguration

Alle laufzeitrelevanten Einstellungen werden via `.env` parametrisiert. Eine
Vorlage mit den unterstuetzten Variablen liegt in [`.env.example`](.env.example):

| Variable                    | Zweck                                                                |
| --------------------------- | -------------------------------------------------------------------- |
| `BACKEND_PORT`              | Host-Port-Mapping fuer das Backend                                   |
| `FRONTEND_PORT`             | Host-Port-Mapping fuer das Frontend                                  |
| `ASPNETCORE_ENVIRONMENT`    | `Production`, `Staging` oder `Development`                           |
| `BACKEND_LOG_LEVEL`         | Default-Log-Level der .NET-Logging-Infrastruktur                     |
| `BACKEND_CONNECTION_STRING` | EF Core / SQLite Verbindungszeichenfolge (Default `/data/...`)       |
| `API_BASE_URL`              | Server-only URL, mit der der Next.js-Server das Backend aufruft      |

Geheimnisse gehoeren nicht ins Repository: `.env` ist git-ignored, lediglich
`.env.example` wird committet.

## Lokale Entwicklung ohne Docker

| Sub-Projekt | Befehl                                                                                            |
| ----------- | ------------------------------------------------------------------------------------------------- |
| Backend     | `dotnet run --project SolarTracker.Backend/SolarTracker.Api`                                      |
| Frontend    | `cd SolarTracker.Frontend && npm ci && API_BASE_URL=http://localhost:5058 npm run dev`            |

Im Dev-Modus laeuft Next.js auf <http://localhost:3000>; alle Backend-Aufrufe
gehen serverseitig an die Adresse in `API_BASE_URL`. Damit ist der Datenfluss
in Dev und Prod identisch — kein Vite-Proxy, keine CORS-Spezialregeln.

## Konventionen

Cursor-Regeln strukturieren das Projekt auf drei Ebenen:

- [.cursor/rules/](.cursor/rules/) — projektuebergreifende Konventionen (Quality-Bar, API-Vertrag, Containerisierung, Compose-Orchestrierung, README-Disziplin, Security, Observability).
- [SolarTracker.Backend/.cursor/rules/](SolarTracker.Backend/.cursor/rules/) — Backend-spezifische Regeln (Layering, C#-Performance, Logging, Tests, Dockerfile).
- [SolarTracker.Frontend/.cursor/rules/](SolarTracker.Frontend/.cursor/rules/) — Frontend-spezifische Regeln (App-Router-Architektur, TS-Standards, State-Management, Data-Fetching/BFF, Styling, Performance, A11y, Dockerfile).

## Weiterfuehrende READMEs

- [SolarTracker.Frontend/README.md](SolarTracker.Frontend/README.md) — Frontend-Stack im Detail
- [SolarTracker.Backend/SolarTracker.Tests/IntegrationTests/README.md](SolarTracker.Backend/SolarTracker.Tests/IntegrationTests/README.md) — Backend-Integrationstests
