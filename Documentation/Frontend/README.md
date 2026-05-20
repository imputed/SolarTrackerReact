# SolarTracker Frontend

Next.js 16 (App Router) + React 19 + TypeScript dashboard for the SolarTracker
Backend. Served by `next start` on Node 24 LTS and shipped as a Docker
container.

## Runtime Model

- Single Next.js server process. Container exposes port `8080`; the host port
  is `FRONTEND_PORT` from `.env` (default `3000`).
- The browser only ever talks to the Next.js server: HTML / RSC payloads on
  one end and same-origin API calls under `/api/v1/...` on the other.
- The Next.js server talks to the Backend via the server-only environment
  variable `API_BASE_URL`. That variable never reaches the browser bundle.
- Container healthcheck at `GET /healthz` (`app/healthz/route.ts` returns
  `200 OK`).

## Tech Stack

| Area         | Choice                                                                  |
| ------------ | ----------------------------------------------------------------------- |
| Runtime      | Node.js 24 LTS                                                          |
| Framework    | Next.js 16, App Router, standalone build output                         |
| UI           | React 19 (Server Components + Client Components)                        |
| Styling      | Tailwind CSS 3 + shadcn/ui + Radix Primitives                           |
| Server data  | `fetch` wrapper `backendFetch` (RSC + BFF), validated with Zod          |
| Client data  | TanStack Query 5 + Axios against same-origin `/api/v1`                  |
| Client state | Zustand stores under `src/store/`                                       |
| Forms        | React Hook Form + Zod resolver                                          |
| Quality      | ESLint (`eslint-config-next`), TypeScript strict, Prettier              |

## Folder Layout

```
app/
  layout.tsx                     Root layout (sidebar, QueryClientProvider).
  providers.tsx                  Client wrapper for QueryClient + devtools.
  globals.css                    Tailwind layer + theme tokens.
  page.tsx                       Dashboard (Server Component).
  installation-sites/page.tsx    Wrapper -> InstallationSitesView.
  solar-panels/page.tsx          Wrapper -> SolarPanelsView.
  configuration/page.tsx         Wrapper -> ConfigurationView.
  api/v1/[...path]/route.ts      BFF: proxies any method to ${API_BASE_URL}/api/v1/<path>.
  healthz/route.ts               Container health probe.

src/
  api/
    client.ts                    Axios instance bound to baseURL "/api/v1".
    queryKeys.ts                 Hierarchical query-key factory.
  components/
    ui/                          shadcn-generated primitives (do not hand-edit).
    shared/<name>/               Shared UI modules (e.g. sidebar/, states/); private helpers in functions/.
  features/
    files/                       api.ts + hooks.ts (TanStack Query wrappers).
    detection/                   api.ts + hooks.ts.
    installation-sites/          Installation-sites table, detail, form dialog; view hook.
    solar-panels/                Solar-panel form, table, detail, sensors, motors, tracking; view hook.
    home/                        Dashboard section and main-section scroll hook.
    linear-motors/               Manual motor command wrapper and mutation hook.
    settings/                    api.ts + hooks.ts.
  lib/
    schemas.ts                   Zod schemas mirroring the Backend DTOs.
    server-api.ts                backendFetch: server-only fetch + Zod parse.
    utils.ts                     cn(), formatDate(), formatNumber().
  types/                         Handwritten types by domain (pairings, api, components/shared, …).
  views/<name>/                  Route-level Client Components (`"use client"`); private helpers in functions/.
  store/                         Zustand stores for UI state.
```

## Data Flow

- **Server Components** (everything in `app/` that is not marked
  `"use client"`) call `backendFetch(path, schema)` from `src/lib/server-api.ts`.
  That fetch goes from the Next.js server directly to
  `${API_BASE_URL}/api/v1/...` and validates the response with Zod. The
  browser never sees `API_BASE_URL`.
- **Client Components** (`src/views/*View.tsx`, anything under
  `src/features/`) use `axios` with `baseURL: "/api/v1"`. The browser hits the
  Next.js server itself; no cross-origin requests, no CORS.
- The **BFF route handler** `app/api/v1/[...path]/route.ts` accepts every HTTP
  method (`GET`/`POST`/`PUT`/`PATCH`/`DELETE`/`HEAD`/`OPTIONS`) and proxies
  the request 1:1 to `${API_BASE_URL}/api/v1/<path>`. Status code,
  `Content-Type`, and body are forwarded unchanged so Backend RFC 7807
  `application/problem+json` responses reach the form layer intact.
- `API_BASE_URL` is server-only. It must never be prefixed with
  `NEXT_PUBLIC_`; doing so would leak the Backend URL into the browser bundle
  and break the BFF trust boundary.

## API Contract Mirroring

- Every Backend DTO consumed by the Frontend has a matching Zod schema in
  `src/lib/schemas.ts`. TypeScript types are derived from the schemas with
  `z.infer<typeof Schema>`.
- Props, API helpers, and UI-only shapes that are not Zod-backed live under
  `src/types/<domain>/` (see `SolarTracker.Frontend/.cursor/rules/12-type-organization.mdc`).
- Browser callers live under `src/api/` and `src/features/<area>/api.ts` and
  call the same-origin prefix.
- Server callers go through `backendFetch` and use `API_BASE_URL`.
- Validation errors come back as RFC 7807 `ProblemDetails` with `errors`
  keyed by field; the form layer maps them onto React Hook Form fields
  without hand-rolling messages.

## Pages

| Route                  | Page (Server)          | View (Client)              | Purpose                                                                                |
| ---------------------- | ---------------------- | -------------------------- | -------------------------------------------------------------------------------------- |
| `/`                    | `app/page.tsx`         | -                          | Dashboard with the optimization schedule and per-site status cards.                    |
| `/installation-sites`  | `app/installation-sites/page.tsx` | `InstallationSitesView` | List + CRUD for installation sites plus live tilt/current reads and manual linear-motor steering from connected SoC devices. |
| `/solar-panels`        | `app/solar-panels/page.tsx`       | `SolarPanelsView`       | Per-panel display for paired motors and sensors plus tracking config. Hardware creation/deletion is owned by SoC pairing. |
| `/configuration`       | `app/configuration/page.tsx`      | `ConfigurationView`     | Global schedules: optimization and instrumentation capture intervals.                |
| `/pairings`            | `app/pairings/page.tsx`           | `PairingsView`          | Pending SoC device pairings. New devices require site and name before approve/deny. Re-pairing requests with `matchedDevice` from `GET /api/v1/soc-pairings/pending` are approved automatically and refresh pairing-related queries. |

`SolarPanelsView` displays paired motors and sensors as semantic inventory only:
no component ids, GPIO pins, multiplexer channels, or I2C addresses are shown or
edited. Those rows are created or replaced when an operator approves a SoC
pairing manifest. The Frontend continues to address panels by the database
integer `SolarPanel.Id`; the paired module GUID is displayed as contract data
only.

Selecting an installation site in the table opens `InstallationSiteDetail` with
the linked solar-panel list and panel drill-down only; site name and coordinates
are not repeated as summary tiles (they stay in the table row and the edit
dialog). The **Panel** column shows the SoC **Gerätename** from pairing approval
(`GET /api/v1/soc-devices`, matched by `installationSiteId`); when no device
is enrolled it falls back to `#<panelId>`. Clicking a solar-panel row toggles the panel detail block; clicking the
same row again collapses it. The Motoren, Neigungssensor, and Stromsensor counts use `MotorCountButton`,
`TiltCountButton`, and `CurrentCountButton` (each takes only a
`HardwareTypeCount[]` list); labels and dialog copy are internal. Lists are
built in `InstallationSiteDetail` via `groupHardwareByType` and
`sensorTypeSummary`.

`InstallationSitesView` exposes panel-level `Hoch`, `Runter`, and `Stop` for the
selected panel when it has paired motors and the installation site has a live
SoC connection (`GET /api/v1/soc-devices`, `isConnected`). **Wert abrufen** for tilt/current
sensors and panel move commands are disabled when the site is not connected. Move commands are disabled per panel
while a command is pending and for one second after success. `Stop` remains
available while the panel is active and the UI also sends an automatic safety
stop after one second.
Backend `429` responses are shown as a German wait message using the
`Retry-After` header.

The edit dialog (`InstallationSiteFormDialog`) offers **Konfigurierte Pairings
löschen** when the site already has paired hardware (`hasConfiguredPairing`).
A stacked `RevokeConfiguredPairingDialog` (Radix `AlertDialog`) asks for
confirmation before the destructive action runs. On confirm it calls
`DELETE /api/v1/installation-sites/{id}/configured-pairing` (closes the live SoC
hub connection via `PairingRevoked`, removes all solar panels for the site, and
deletes the enrolled SoC device),
closes both dialogs on success, and invalidates installation-site, panel,
SoC-device, and pairing queries.

## Component Size and View Extraction

- Handwritten production `.ts` / `.tsx` files should stay at or below **200 lines** (see `10-file-size-limit.mdc`).
- When a route view (`src/views/**/<Name>View.tsx`) grows past that threshold, treat it as an orchestrator only:
  - Extract UI into `src/features/<domain>/components/<kebab>/<Component>.tsx` (one subfolder per subcomponent).
  - Extract state, queries, and handlers into `src/features/<domain>/hooks/`.
  - Prefer `src/views/<kebab>/<name>-view/<Name>View.tsx` for the thin shell.
- Example target: `InstallationSitesView` composes `InstallationSitesTable`, `InstallationSiteDetail`, and `InstallationSiteFormDialog` from `src/features/installation-sites/`.
- See `SolarTracker.Frontend/.cursor/rules/14-view-component-size.mdc`.

## Component Private Helpers

- Non-exported pure helpers for a single component or view live in `<module-dir>/functions/<kebab-name>.ts` (one named export per file).
- Examples: `src/components/shared/sidebar/functions/is-active.ts`, `src/features/installation-sites/functions/format-recorded-at.ts`, `src/features/pairings/components/pairings-card/functions/partition-pending-pairings.ts`.
- See `SolarTracker.Frontend/.cursor/rules/13-component-functions.mdc`.

## Forms and Validation

- React Hook Form + the Zod resolver from `@hookform/resolvers/zod`.
- Field-level errors come either from the local schema (fast feedback) or
  from the Backend `ProblemDetails.errors` after the submit returns `400`.
- The form layer never hand-rolls validation messages; the Zod schema and the
  Backend are the only sources of error text.

## Configuration

| Variable                 | Scope             | Purpose                                                                       |
| ------------------------ | ----------------- | ----------------------------------------------------------------------------- |
| `API_BASE_URL`           | Server only       | Base URL the Next.js server uses to reach the Backend (`http://backend:8080` in Compose). |
| `NEXT_TELEMETRY_DISABLED`| Build + Runtime   | Optional. Set to `1` to silence Next.js telemetry.                            |
| `NODE_ENV`               | Build + Runtime   | `production` in the container, `development` for `npm run dev`.               |

## Docker

The image uses a multi-stage `node:24-alpine` build. The final runtime stage
copies only `.next/standalone/`, `.next/static/`, and `public/`, runs as a
non-root user (`nextjs`, UID `1001`), exposes container port `8080`, and
declares a `HEALTHCHECK` against `/healthz`.

```bash
docker build -t solartracker/frontend:local .
docker run --rm -p 3000:8080 \
  -e API_BASE_URL=http://host.docker.internal:8080 \
  solartracker/frontend:local
```

Under `docker compose up -d --build` from the repository root, `API_BASE_URL`
is wired automatically to `http://backend:8080` over the compose network.

## Local Development

```bash
cd SolarTracker.Frontend
npm ci
npm run dev:standalone
```

The dev server runs on `http://localhost:3000`. The `dev:standalone` script
sets `API_BASE_URL=http://localhost:8080`, matching the Backend
`launchSettings.json` HTTP profile. Backend RSC fetches and browser-to-BFF calls
both go through `API_BASE_URL`, so the data path is identical to production (no
Vite proxy, no CORS rules).

## Scripts

```bash
npm run dev         # Next.js dev server on port 3000
npm run dev:standalone  # Dev server on port 3000 with API_BASE_URL=http://localhost:8080
npm run build       # Production build (Next standalone)
npm run start       # Production server on port 8080
npm run start:standalone # Production server on port 8080 with API_BASE_URL=http://localhost:8080
npm run lint        # ESLint (eslint-config-next)
npm run typecheck   # tsc --noEmit
npm run format      # Prettier
```
