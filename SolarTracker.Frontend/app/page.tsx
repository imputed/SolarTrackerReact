import { Clock3, Link2 } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { StatCard } from "@/components/shared/StatCard";
import { backendFetch } from "@/lib/server-api";
import { solarOptimizationScheduleConfigurationSchema } from "@/lib/schemas";

export const dynamic = "force-dynamic";

export default async function DashboardPage() {
  const schedule = await backendFetch(
    "/solar-optimization-schedule",
    solarOptimizationScheduleConfigurationSchema,
  );

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="Dashboard"
        description="Live-Status der Verbindung zwischen Frontend und SolarTracker.Backend."
      />

      <div className="grid gap-4 md:grid-cols-2">
        <StatCard
          title="Backend-Status"
          value="Verbunden"
          icon={Link2}
          description="Verbindung aktiv."
        />
        <StatCard
          title="Optimierungsintervall"
          value={`${schedule.intervalMinutes} min`}
          icon={Clock3}
          description="Aktuell konfiguriert."
        />
      </div>
    </div>
  );
}
