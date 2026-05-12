# React Dashboard

Production-grade React + TypeScript Dashboard für die AphidDetector Minimal API.

## Tech Stack

| Bereich        | Technologie                          |
|----------------|--------------------------------------|
| Framework      | React 18 + TypeScript (strict)       |
| Build Tool     | Vite                                 |
| UI             | shadcn/ui + Tailwind CSS             |
| Routing        | React Router v6                      |
| Server State   | TanStack Query v5                    |
| Client State   | Zustand                              |
| Forms          | React Hook Form + Zod                |
| HTTP Client    | Axios                                |
| Charts         | Recharts                             |

## Setup

```bash
npm install
npm run dev
```

Das Dev-Server-Proxy leitet `/api` automatisch an `http://localhost:5000` weiter
(konfigurierbar in `vite.config.ts`).

## Projektstruktur

```
src/
├── api/              # Axios-Instanz & Query-Keys
├── components/
│   ├── ui/           # shadcn-Komponenten
│   └── shared/       # Layout, StatCard, States, Sidebar
├── features/         # Feature-Slices
│   ├── dashboard/    # api.ts + hooks.ts
│   ├── files/        # api.ts + hooks.ts
│   ├── detection/    # api.ts + hooks.ts
│   └── settings/     # api.ts + hooks.ts
├── hooks/            # Globale Custom Hooks
├── lib/
│   ├── schemas.ts    # Zod-Schemas & TypeScript-Typen
│   └── utils.ts      # cn(), formatDate(), formatNumber()
├── pages/            # Route-Level Komponenten
├── store/            # Zustand Stores
└── router.tsx        # React Router Konfiguration
```

## API-Endpunkte (erwartet)

| Methode | Pfad                        | Beschreibung                    |
|---------|-----------------------------|---------------------------------|
| GET     | /api/v1/dashboard/stats     | KPI-Kennzahlen                  |
| GET     | /api/v1/dashboard/activity  | Aktivitäts-Zeitreihe (30 Tage)  |
| GET     | /api/v1/files               | Dateiliste (paginiert)          |
| DELETE  | /api/v1/files/:id           | Datei löschen                   |
| POST    | /api/v1/files/:id/predict   | Erkennung starten               |
| GET     | /api/v1/detections          | Erkennungsliste (paginiert)     |
| GET     | /api/v1/configuration       | Konfiguration lesen             |
| PUT     | /api/v1/configuration       | Konfiguration aktualisieren     |

## Scripts

```bash
npm run dev      # Entwicklungsserver
npm run build    # Produktions-Build
npm run lint     # ESLint
npm run format   # Prettier
npm run preview  # Produktions-Build lokal vorschauen
```
