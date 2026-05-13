# SolarTracker Frontend

Production-grade Next.js + TypeScript Dashboard fuer die SolarTracker Minimal API.

## Tech Stack

| Bereich      | Technologie                                                    |
| ------------ | -------------------------------------------------------------- |
| Runtime      | Node.js 24 LTS                                                 |
| Framework    | Next.js 16 (App Router, Standalone Output)                     |
| UI           | React 19 (Server Components + Client Components)               |
| Styling      | Tailwind CSS 3 + shadcn/ui + Radix Primitives                  |
| Server-Daten | TanStack Query 5 (client) + serverseitiger `fetch` Wrapper     |
| Client State | Zustand                                                        |
| Forms        | React Hook Form + Zod                                          |
| HTTP Client  | Axios (Browser), nativer `fetch` (Server)                      |

## Setup (lokal, ohne Docker)

```bash
npm ci
API_BASE_URL=http://localhost:5058 npm run dev
```

Der Dev-Server laeuft auf <http://localhost:3000>. `API_BASE_URL` ist die
serverseitige Adresse des Backends; sie wird ausschliesslich vom Next.js-Server
verwendet und gelangt nie in den Browser.

## Projektstruktur

```
app/
├── layout.tsx                       # Root-Layout (Sidebar, QueryClientProvider)
├── providers.tsx                    # QueryClientProvider, Devtools (Client)
├── globals.css                      # Tailwind + Theme-Tokens
├── page.tsx                         # Dashboard (Server Component, RSC)
├── installation-sites/page.tsx      # Wrapper -> InstallationSitesView (Client)
├── solar-panels/page.tsx            # Wrapper -> SolarPanelsView (Client)
├── configuration/page.tsx           # Wrapper -> ConfigurationView (Client)
├── api/v1/[...path]/route.ts        # BFF: proxied an ${API_BASE_URL}/api/v1/...
└── healthz/route.ts                 # Container-Healthcheck

src/
├── api/
│   ├── client.ts                    # Axios-Instanz, baseURL = "/api/v1"
│   └── queryKeys.ts                 # Hierarchische Query-Key-Factory
├── components/
│   ├── ui/                          # shadcn-Primitives (nicht direkt editieren)
│   └── shared/                      # Sidebar, PageHeader, StatCard, States
├── features/                        # Feature-Slices
│   ├── files/                       # api.ts + hooks.ts
│   ├── detection/                   # api.ts + hooks.ts
│   └── settings/                    # api.ts + hooks.ts
├── lib/
│   ├── schemas.ts                   # Zod-Schemas + abgeleitete TS-Typen
│   ├── server-api.ts                # `backendFetch` (server-only, RSC/BFF)
│   └── utils.ts                     # cn(), formatDate(), formatNumber()
├── views/                           # Route-Level Client Views
└── store/                           # Zustand-Stores fuer UI-State
```

## Datenfluss

- **Server Components** (`app/page.tsx`) holen ihre Daten ueber
  `backendFetch(path, schema)` aus `src/lib/server-api.ts`. Der Fetch geht
  direkt an `${API_BASE_URL}/api/v1/...` und validiert die Antwort mit Zod.
- **Client Components** (`src/views/*View.tsx` und alles in `src/features/`)
  reden via `axios` mit `baseURL: "/api/v1"` ausschliesslich mit dem
  Next.js-Server selbst.
- Diese Aufrufe nimmt der **BFF-Route-Handler** `app/api/v1/[...path]/route.ts`
  entgegen und proxied sie 1:1 an `${API_BASE_URL}/api/v1/<path>`. Methode,
  Header, Body und Statuscode bleiben unveraendert.
- `API_BASE_URL` ist serverseitig und muss niemals mit `NEXT_PUBLIC_`
  praefixiert werden.

## Environment Variablen

| Variable                  | Geltungsbereich  | Beschreibung                                                      |
| ------------------------- | ---------------- | ----------------------------------------------------------------- |
| `API_BASE_URL`            | Nur Server       | Basis-URL des Backends fuer RSC und BFF (`http://backend:8080` in Compose) |
| `NEXT_TELEMETRY_DISABLED` | Build + Runtime  | Optional; auf `1` setzen, um Next.js-Telemetrie zu deaktivieren    |
| `NODE_ENV`                | Build + Runtime  | `production` im Container; `development` lokal                    |

## Scripts

```bash
npm run dev         # Next.js Dev Server (Port 3000)
npm run build       # Produktions-Build (Next standalone)
npm run start       # Produktions-Server auf Port 8080
npm run lint        # ESLint (eslint-config-next)
npm run typecheck   # tsc --noEmit
npm run format      # Prettier
```

## Docker

Der Container baut mit Multi-Stage `node:24-alpine`, kopiert anschliessend nur
`.next/standalone`, `.next/static` und `public/` in das Runtime-Image und
startet `node server.js` als nicht-privilegierter Benutzer (`nextjs`, UID
1001). Der Container exponiert Port `8080` und exposed die Healthcheck-Route
`/healthz`.

```bash
docker build -t solartracker/frontend:local .
docker run --rm -p 3000:8080 \
  -e API_BASE_URL=http://host.docker.internal:5058 \
  solartracker/frontend:local
```

Im Compose-Verbund (`docker compose up -d --build` im Repository-Root) wird
`API_BASE_URL` automatisch auf `http://backend:8080` gesetzt.
