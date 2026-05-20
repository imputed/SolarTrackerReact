# SolarTracker

Solartracking-Plattform aus drei eigenstaendigen Laufzeit-Sub-Projekten plus
einem gemeinsam genutzten Contracts-Projekt. Backend und Frontend laufen
gemeinsam per Docker Compose; der **SoC-Interface-Worker** laeuft nativ auf der
Hardware vor Ort (z. B. Raspberry Pi) und verbindet sich per SignalR zurueck
zum Backend.

| Sub-Projekt    | Stack                                                                                       | Laufzeit                | Pfad                                                          |
| -------------- | ------------------------------------------------------------------------------------------- | ----------------------- | ------------------------------------------------------------- |
| Backend        | .NET 10 Minimal API, EF Core (SQLite), FluentValidation, OpenAPI/Scalar, SignalR            | Docker Compose          | [SolarTracker.Backend/](SolarTracker.Backend/)                |
| Frontend       | Next.js 16 (App Router) + React 19 + TypeScript (strict), Tailwind + shadcn, TanStack Query | Docker Compose          | [SolarTracker.Frontend/](SolarTracker.Frontend/)              |
| SoC-Interface  | .NET 10 Worker, `System.Device.Gpio`, SignalR-Client                                        | systemd (nativ on-host) | [SolarTracker.SoCInterface/](SolarTracker.SoCInterface/)      |
| SoC-Contracts  | .NET 10 shared transport contracts for Backend <-> SoCInterface                            | library                 | [SolarTracker.Contracts/](SolarTracker.Contracts/)            |

## Voraussetzungen

- Docker Engine 24 oder neuer
- Docker Compose v2 (`docker compose ...`, nicht das alte `docker-compose`)
- Node.js 24 LTS, falls das Frontend ausserhalb von Docker entwickelt wird
- .NET 10 SDK auf der Build-Maschine, falls der SoC-Worker fuer ein Geraet publiziert wird (`-r linux-arm64` / `-r linux-arm`)

## Schnellstart

```bash
cp .env.example .env
docker compose up -d --build
```

Wenn ein **SoC-Worker** auf dem Host laeuft (`SolarTracker.SoCInterface`), muss in `.env`
`SOC_INTERFACE_MODE=SignalR` stehen (steht so in `.env.example`). Mit `Fake` verarbeitet
nur der Backend-Container die Befehle — die SoC-Konsole bleibt leer. Nach Aenderung:

```bash
docker compose up -d --force-recreate backend
```

Der Worker nutzt `SoCInterface__BackendUrl=http://localhost:8081` (soc-edge, nicht Port 8080).

Beim ersten Start werden beide Images gebaut, die SQLite-Datenbank im
benannten Volume `solartracker_data` angelegt und die EF-Core-Migrationen
beim Hochfahren des Backends ausgefuehrt. Strukturierte Backend-Logs
gehen weiterhin nach stdout (Docker-Logging-Driver); zusaetzlich schreibt
das Backend ein rollierendes Tages-Logfile in das benannte Volume
`solartracker_logs` (Default-Aufbewahrung **7 Tage**, konfigurierbar via
`BACKEND_LOG_RETENTION_DAYS`).

Der Backend-Container wird bewusst aus dem Repository-Root als Build-Kontext
gebaut, weil das Backend die gemeinsamen SoC-Contracts unter
`SolarTracker.Contracts/` referenziert.

## Ports und URLs

Die folgenden Ports werden ueber die `.env` konfiguriert (Defaults in Klammern):

| Service       | Host-Port              | URL                                                  |
| ------------- | ---------------------- | ---------------------------------------------------- |
| Frontend      | `FRONTEND_PORT` (3000) | <http://localhost:3000>                              |
| Backend (ops) | `BACKEND_PORT` (8080)  | <http://localhost:8080>                              |
| API-Doku      | `BACKEND_PORT` (8080)  | <http://localhost:8080/scalar/v1> (nur in Dev)       |
| Health BE     | `BACKEND_PORT` (8080)  | <http://localhost:8080/health>                       |
| Health FE     | `FRONTEND_PORT` (3000) | <http://localhost:3000/healthz>                      |
| SoC-Devices   | `BACKEND_PORT` (8080)  | <http://localhost:8080/api/v1/soc-devices>           |
| SoC-Edge      | `SOC_EDGE_PORT` (8081) | <http://localhost:8081> (Reverse Proxy fuer SoC)     |
| SoC-Pairing   | `SOC_EDGE_PORT` (8081) | <http://localhost:8081/api/v1/soc-pairings/start>    |
| SoC-Hub       | `SOC_EDGE_PORT` (8081) | <http://localhost:8081/hubs/soc-interface> (SignalR) |

`BACKEND_PORT` ist die **Operator-/Dev-Schnittstelle** (Scalar, full
`/api/v1/...`, Logs, Healthchecks). In Produktion gehoert dieser Port
**nicht** ins oeffentliche Internet; er bleibt auf dem Operator-Netz.

`SOC_EDGE_PORT` ist die **einzige Geraete-Schnittstelle**, die ein externer
SoC-Worker erreichen muss. Der `soc-edge`-Service (nginx) gibt dort genau
diese Pfade frei:

- `GET /api/v1/soc/hardware-types`
- `POST /api/v1/soc-pairings/start`
- `POST /api/v1/soc-pairings/token`
- `/hubs/soc-interface` (SignalR, inklusive WebSocket-Upgrade)

Alles andere beantwortet der Edge mit `404`. So bleibt die operative API
gegen das externe Geraet vollstaendig geschlossen.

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

    subgraph Backend["Backend - .NET 10 Container<br/>ASP.NET Core, Port 8080 (intern)"]
        API["Minimal API<br/>/api/v1/*"]
        Hub["SignalR Hub<br/>/hubs/soc-interface"]
        DB[("SQLite<br/>/data Volume")]
    end

    subgraph Edge["SoC Edge - nginx (Container)<br/>Reverse Proxy, Port 8081 (publik)"]
        Allow["Allowlist<br/>GET /api/v1/soc/hardware-types<br/>POST /api/v1/soc-pairings/start<br/>POST /api/v1/soc-pairings/token<br/>/hubs/soc-interface"]
    end

    subgraph SoC["SoC Interface Worker - native auf Geraet<br/>linux-arm64, systemd, kein Docker"]
        Worker["BackgroundService<br/>HubConnection Client"]
        Loop["ClosedLoopMoveCoordinator<br/>Domain Service"]
        Gpio["GPIO Adapter<br/>System.Device.Gpio"]
    end

    Browser -- "/api/v1/* same origin" --> BFF
    Browser -- "HTML / RSC payload" --> RSC
    RSC -- "server-side fetch<br/>API_BASE_URL/api/v1/*" --> API
    BFF -- "proxied fetch<br/>API_BASE_URL/api/v1/*" --> API
    API --> DB
    Worker -- "Pairing + WebSocket<br/>Bearer-Token" <--> Allow
    Allow -- "proxy<br/>backend:8080" --> API
    Allow -- "proxy<br/>backend:8080" --> Hub
    Hub -. "MovePanelToTarget<br/>MoveUp/MoveDown/Stop/ReadTilt" .-> Worker
    Worker --> Loop
    Loop --> Gpio
```

Die Architektur folgt einer strikten Trennung:

- **Frontend** ist die einzige oeffentlich erreichbare Web-Komponente fuer
  Browser-Clients.
- **Backend** ist im Compose-Netz `solartracker_net` erreichbar und besitzt
  zwei Inbound-Schnittstellen: die HTTP-API fuer das Frontend und den
  SignalR-Hub fuer SoC-Geraete.
- **SoC-Edge** (`soc-edge`-Service, nginx) ist die *einzige* Schnittstelle,
  die externen SoC-Geraeten zur Verfuegung steht. Sie erlaubt ausschliesslich
  die Pairing-Endpunkte und den SignalR-Hub-Prefix; alles andere wird am Edge
  mit `404` abgewiesen. Der Backend-Port selbst muss in Produktion **nicht**
  oeffentlich erreichbar sein.
- **SoC-Interface-Worker** laeuft pro Installationsstandort als eigener Prozess
  auf der Hardware. Er ist *Outbound-only*: keine eingehenden Ports, keine
  Public-Adresse. Authentifizierung erfolgt ueber einen per-Geraet ausgestellten
  Bearer-Token (siehe [SoC-Geraete in Betrieb nehmen](#soc-geraete-in-betrieb-nehmen)).

### Frontend (Next.js)

- Die App nutzt den **App Router** (`SolarTracker.Frontend/app/`). Routen werden ueber Dateien definiert; ein gemeinsames Root-Layout in `app/layout.tsx` haengt die Sidebar und den `QueryClientProvider` ein.
- **Server Components** (Standard in `app/`) holen ihre Daten ueber den serverseitigen Fetcher `backendFetch` aus `src/lib/server-api.ts`. Dieser Pfad verlaesst die Frontend-Maschine nie und nutzt die nur serverseitig verfuegbare Variable `API_BASE_URL`.
- **Client Components** (markiert mit `"use client"`, leben in `src/views/`, `src/features/`, `src/components/`) verwenden TanStack Query gegen den **gleichen Origin** unter dem Praefix `/api/v1/...`.
- Diese Aufrufe schlaegt der Next.js-Server an die **BFF-Route** `app/api/v1/[...path]/route.ts` weiter, die alle Methoden (GET/POST/PUT/PATCH/DELETE/HEAD/OPTIONS) transparent an `${API_BASE_URL}/api/v1/...` weiterleitet.

### Backend (.NET 10 Minimal API)

- Stellt die fachliche API unter `/api/v1/...` bereit und ist intern via Service-Namen `backend:8080` erreichbar.
- Persistenz erfolgt in SQLite auf dem benannten Volume `solartracker_data`; Migrationen laufen beim Container-Start (`Database.MigrateAsync`).
- RFC 7807 (`application/problem+json`) ist das einheitliche Fehlerformat; das Frontend mappt `ProblemDetails.errors` auf Formularfelder.
- Hardware-Aufrufe gehen ueber das Domain-Port-Interface (`IPanelMovementExecutor`, `ISteeringCommandReceiver`, `ITiltMeasuringUnitPositionReader`). Im Compose-Modus `SOC_INTERFACE_MODE=Fake` werden diese Ports in-process simuliert; im Modus `SignalR` dispatched das Backend jede Operation ueber den `/hubs/soc-interface`-Hub an den SoC-Worker des jeweiligen Standorts.

### SoC-Interface (.NET 10 Worker, nativ)

- Genau **ein** Worker pro Installationsstandort, laeuft als systemd-Unit auf dem SoC.
- Bidirektionale SignalR-Verbindung zum Backend (`HubConnection` mit `WebSockets`); der Token aus `POST /api/v1/soc-devices` wird als Bearer mitgegeben und auf Backend-Seite gegen den gespeicherten Hash gepruefte.
- Closed-Loop (`MovePanelToTarget`) laeuft **on-device**: der Worker liest den Tilt, treibt die Motoren, wartet und stoppt – das Backend bekommt nur das terminale Ergebnis. Feingranulare Methoden (`MoveUp`/`MoveDown`/`Stop`/`ReadTilt`) bleiben fuer kuenftige manuelle UI-Steuerung erhalten.
- Hardware-Adapter werden per `SoCInterface__Mode` (`Real` / `Fake`) gewaehlt; auf Entwicklungsmaschinen ohne GPIO laeuft alles unter `Fake`.

Details, Build- und Deployment-Schritte: [Documentation/SoCInterface/README.md](Documentation/SoCInterface/README.md).

### Datenfluss im Detail

| Szenario                              | Pfad im Browser                      | Pfad im Frontend-Server                                | Endpunkt am Backend                                  |
| ------------------------------------- | ------------------------------------ | ------------------------------------------------------ | ---------------------------------------------------- |
| Dashboard (RSC)                       | nur HTML/RSC-Payload                 | `backendFetch` -> direktes `fetch`                     | `GET /api/v1/solar-optimization-schedule/`           |
| Liste/Details, Forms (Client)         | `axios` gegen `/api/v1/...`          | `app/api/v1/[...path]/route.ts` proxied via `fetch`    | `GET|POST|PUT|DELETE /api/v1/...`                    |
| Healthcheck Frontend (Docker)         | `wget http://localhost:8080/healthz` | `app/healthz/route.ts` antwortet `200 OK`              | -                                                    |
| Healthcheck Backend (Docker)          | -                                    | -                                                      | `GET /health`                                        |
| Optimierung anstossen                 | `POST /api/v1/installation-sites/{id}/optimize` | wie oben                                    | `IPanelMovementExecutor` -> SignalR -> SoC-Worker    |
| SoC anbinden                          | -                                    | -                                                      | `POST /api/v1/soc-devices` (einmalig) + `/hubs/soc-interface` |

### Sicherheits- und Trust-Boundaries

- `API_BASE_URL` ist server-only. Wird die Variable jemals mit `NEXT_PUBLIC_` praefixiert, leakt sie in den Browser-Bundle und untergraebt die BFF-Trennung.
- Die BFF leitet Backend-Antworten unveraendert weiter (Statuscode, `Content-Type`, Body). Sie erfindet keine eigenen Fehlerformate.
- Das Backend ist im Compose-Netz `solartracker_net` erreichbar; ein extern publizierter `BACKEND_PORT` ist ausschliesslich fuer lokale Debug- und API-Doku-Zwecke gedacht und gehoert in Produktion **nicht** ins oeffentliche Internet.
- Externe SoC-Geraete erreichen das Backend ausschliesslich ueber den `soc-edge`-Service (`SOC_EDGE_PORT`, Default `8081`). Dieser nginx-Proxy erlaubt nur den Hardware-Type-Katalog, die Pairing-Endpunkte und den `/hubs/soc-interface`-Prefix; alle anderen Pfade beantwortet er mit `404`.
- SoC-Geraete authentifizieren sich am `/hubs/soc-interface`-Hub ueber einen per-Geraet ausgestellten Bearer-Token. Klartext-Token werden ausschliesslich einmalig zum Erstellungszeitpunkt zurueckgegeben; persistiert wird nur der Hash. Token kompromittiert: `DELETE /api/v1/soc-devices/{id}` und neu ausstellen.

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

| Variable                    | Zweck                                                                                  |
| --------------------------- | -------------------------------------------------------------------------------------- |
| `BACKEND_PORT`              | Host-Port-Mapping fuer das Backend (Operator/Dev; **nicht** publik exposen)            |
| `FRONTEND_PORT`             | Host-Port-Mapping fuer das Frontend                                                    |
| `SOC_EDGE_PORT`             | Host-Port-Mapping fuer den `soc-edge`-Reverse-Proxy (einzige SoC-Geraete-Schnittstelle) |
| `ASPNETCORE_ENVIRONMENT`    | `Production`, `Staging` oder `Development`                                             |
| `BACKEND_LOG_LEVEL`         | Default-Log-Level der .NET-Logging-Infrastruktur                                       |
| `BACKEND_LOG_DIRECTORY`     | Verzeichnis fuer rollierende Backend-Log-Files (Default `/var/log/solartracker`)       |
| `BACKEND_LOG_RETENTION_DAYS`| Aufbewahrungstage fuer Backend-Log-Files (Default `7`, aeltere Dateien werden geloescht) |
| `BACKEND_CONNECTION_STRING` | EF Core / SQLite Verbindungszeichenfolge (Default `/data/...`)                         |
| `API_BASE_URL`              | Server-only URL, mit der der Next.js-Server das Backend aufruft                        |
| `SOC_INTERFACE_MODE`        | `SignalR` (dispatch ueber den SoC-Hub, Default) oder `Fake` (nur Backend, ohne SoC-Worker) |

Geheimnisse gehoeren nicht ins Repository: `.env` ist git-ignored, lediglich
`.env.example` wird committet.

## Lokale Entwicklung ohne Docker

| Sub-Projekt    | Befehl                                                                                                  |
| -------------- | ------------------------------------------------------------------------------------------------------- |
| Backend        | `dotnet run --project SolarTracker.Backend/SolarTracker.Api`                                            |
| Frontend       | `cd SolarTracker.Frontend && npm ci && npm run dev:standalone`                                         |
| SoC-Interface  | `dotnet run --project SolarTracker.SoCInterface/SolarTracker.SoCInterface` (mit `SoCInterface:Mode=Fake`) |

Im Dev-Modus laeuft das Backend ueber `launchSettings.json` auf
<http://localhost:8080> und Next.js auf <http://localhost:3000>. Das
Frontend-Script `dev:standalone` setzt `API_BASE_URL=http://localhost:8080`,
sodass alle Backend-Aufrufe serverseitig an dieselbe lokale API-Adresse gehen.
Damit ist der Datenfluss in Dev und Prod identisch — kein Vite-Proxy, keine
CORS-Spezialregeln.

Der SoC-Worker startet standardmaessig im `Fake`-Modus und benoetigt keinen GPIO-Zugriff;
fuer den SignalR-Smoke-Test gegen das laufende Backend wird zusaetzlich ein per
`POST /api/v1/soc-devices` ausgestellter Token in `SoCInterface:DeviceToken`
hinterlegt (User-Secrets-Store oder Umgebungsvariable).

## SoC-Geraete in Betrieb nehmen

Pro Installationsstandort genau **ein** physischer SoC. Der Lebenszyklus ist:

1. **Token ausstellen** (Backend laeuft):

   ```bash
   curl -X POST http://<backend-host>:8080/api/v1/soc-devices \
     -H "Content-Type: application/json" \
     -d '{"installationSiteId": 1, "name": "pi-northsite"}'
   ```

   Antwort enthaelt `token` (`soc_...`) – **wird nur dieses eine Mal** zurueckgegeben.
   Persistiert wird ausschliesslich der Hash.

2. **Worker bauen und ausliefern**:

   ```bash
   dotnet publish SolarTracker.SoCInterface/SolarTracker.SoCInterface/SolarTracker.SoCInterface.csproj \
     -c Release \
     -r linux-arm64 \
     --self-contained true \
     -o ./publish
   rsync -a ./publish/ pi@<soc-host>:/opt/solartracker-soc/
   ```

   Fuer 32-Bit-Targets `-r linux-arm` einsetzen.

3. **Systemd-Unit installieren** (Vorlage:
   [`SolarTracker.SoCInterface/deployment/solartracker-soc.service`](SolarTracker.SoCInterface/deployment/solartracker-soc.service)):

   ```bash
   sudo cp SolarTracker.SoCInterface/deployment/solartracker-soc.service \
     /etc/systemd/system/solartracker-soc.service
   sudo install -m 0600 /dev/stdin /etc/solartracker-soc.env <<'EOF'
   SoCInterface__BackendUrl=http://<soc-edge-host>:8081
   SoCInterface__DeviceToken=soc_eyJ...
   SoCInterface__Mode=Real
   EOF
   sudo systemctl daemon-reload
   sudo systemctl enable --now solartracker-soc.service
   ```

4. **Backend in den Realbetrieb umschalten**: in `.env` `SOC_INTERFACE_MODE=SignalR`
   setzen und `docker compose up -d backend` ausfuehren. Erst dann werden Steuer-Aufrufe
   tatsaechlich an den SoC dispatched.

Vollstaendige Schritt-fuer-Schritt-Anleitung inklusive Hardening und Konfigurationstabelle:
[Documentation/SoCInterface/README.md](Documentation/SoCInterface/README.md).

## Konventionen

Cursor-Regeln strukturieren das Projekt auf vier Ebenen:

- [.cursor/rules/](.cursor/rules/) — projektuebergreifende Konventionen (Quality-Bar, API-Vertrag, Containerisierung, Compose-Orchestrierung, README-Disziplin, Security, Observability, No-Source-Code-Comments).
- [SolarTracker.Backend/.cursor/rules/](SolarTracker.Backend/.cursor/rules/) — Backend-spezifische Regeln (Layering, C#-Performance, Logging, Tests, Dockerfile).
- [SolarTracker.Frontend/.cursor/rules/](SolarTracker.Frontend/.cursor/rules/) — Frontend-spezifische Regeln (App-Router-Architektur, TS-Standards, State-Management, Data-Fetching/BFF, Styling, Performance, A11y, Dockerfile).
- [SolarTracker.SoCInterface/.cursor/rules/](SolarTracker.SoCInterface/.cursor/rules/) — SoC-spezifische Regeln (DDD-Folder-Architektur, Domain Services, Hardware-Adapter, Realtime-Contracts, native Deployment-Discipline).

Detaillierte Funktionsbeschreibungen pro Sub-Projekt liegen unter
[Documentation/](Documentation/) (Backend, Frontend, SoCInterface). Quellcode
selbst enthaelt keine Kommentare — siehe `.cursor/rules/08-no-source-code-comments.mdc`.

## Weiterfuehrende Dokumentation

Alle detaillierten, projektbezogenen Beschreibungen liegen ausschliesslich
unter [`Documentation/`](Documentation/). Sub-Projekt-Ordner enthalten
absichtlich keine eigenen READMEs.

- [Documentation/Backend/README.md](Documentation/Backend/README.md) — Backend-Funktionalitaet, API-Endpoints, Hub, Hintergrunddienste, Sicherheit
- [Documentation/Frontend/README.md](Documentation/Frontend/README.md) — Frontend-Architektur, BFF, Datenfluss, Forms, Docker
- [Documentation/SoCInterface/README.md](Documentation/SoCInterface/README.md) — SoC-Worker, Closed-Loop, Hub-Methoden, Token-Flow, systemd-Setup
