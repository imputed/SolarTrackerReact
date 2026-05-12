import { Clock3, Link2 } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { StatCard } from "@/components/shared/StatCard";
import { LoadingSpinner, ErrorState } from "@/components/shared/States";
import { useDashboardOverview } from "@/features/dashboard/hooks";

export function DashboardPage() {
  const { data, isLoading, isError, refetch } = useDashboardOverview();

  if (isLoading) return <LoadingSpinner text="Verbindung zum Backend wird geprüft..." />;
  if (isError) return <ErrorState onRetry={refetch} />;

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="Dashboard"
        description="Live-Status der Verbindung zwischen Frontend und SolarTracker.Backend."
      />

      {data && (
        <div className="grid gap-4 md:grid-cols-2">
          <StatCard
            title="Backend-Status"
            value="Verbunden"
            icon={Link2}
            description="Verbindung aktiv."
          />
          <StatCard
            title="Optimierungsintervall"
            value={`${data.optimizationSchedule.intervalMinutes} min`}
            icon={Clock3}
            description="Aktuell konfiguriert."
          />
        </div>
      )}
    </div>
  );
}
