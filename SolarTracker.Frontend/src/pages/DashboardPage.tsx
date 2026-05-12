import { Clock3, Link2, Settings2 } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { StatCard } from "@/components/shared/StatCard";
import { LoadingSpinner, ErrorState } from "@/components/shared/States";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { useDashboardOverview } from "@/features/dashboard/hooks";

export function DashboardPage() {
  const { data, isLoading, isError, refetch } = useDashboardOverview();

  if (isLoading) return <LoadingSpinner text="Verbindung zum Backend wird geprueft..." />;
  if (isError) return <ErrorState onRetry={refetch} />;

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="Dashboard"
        description="Live-Status der Verbindung zwischen Frontend und SolarTracker.Backend."
      />

      {data && (
        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
          <StatCard
            title="Backend-Status"
            value="Verbunden"
            icon={Link2}
            description="Die API antwortet erfolgreich."
          />
          <StatCard
            title="API-Basis"
            value="/api"
            icon={Settings2}
            description={data.apiBaseUrl}
          />
          <StatCard
            title="Optimierungsintervall"
            value={`${data.optimizationSchedule.intervalMinutes} min`}
            icon={Clock3}
            description="Wird direkt aus dem Backend geladen."
          />
        </div>
      )}

      <div className="grid gap-6 lg:grid-cols-2">
        <Card>
          <CardHeader>
            <CardTitle>Verfuegbare Bereiche</CardTitle>
            <CardDescription>
              Die UI ist jetzt auf die echten SolarTracker-Endpunkte ausgerichtet.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-3 text-sm text-muted-foreground">
            <div className="flex items-center justify-between rounded-md border p-3">
              <span>Installationsorte abrufen, anlegen und optimieren</span>
              <Badge variant="secondary">/installation-sites</Badge>
            </div>
            <div className="flex items-center justify-between rounded-md border p-3">
              <span>Solarpanels und Panel-Konfiguration verwalten</span>
              <Badge variant="secondary">/solar-panels</Badge>
            </div>
            <div className="flex items-center justify-between rounded-md border p-3">
              <span>Globalen Optimierungsplan konfigurieren</span>
              <Badge variant="secondary">/configuration</Badge>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Entwicklungssetup</CardTitle>
            <CardDescription>
              Das Frontend nutzt den Vite-Proxy fuer lokale `/api`-Aufrufe.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-2 text-sm text-muted-foreground">
            <p>
              Standardziel fuer den Dev-Proxy: <span className="font-medium">http://localhost:5058</span>
            </p>
            <p>
              Optional kann die Axios-Basis per <code>VITE_API_BASE_URL</code> ueberschrieben werden.
            </p>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
