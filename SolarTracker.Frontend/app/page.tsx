import { HomeView } from "@/views/home/HomeView";
import { backendFetch } from "@/lib/server-api";
import { solarOptimizationScheduleConfigurationSchema } from "@/lib/schemas";

export const dynamic = "force-dynamic";

export default async function DashboardPage() {
  const schedule = await backendFetch(
    "/solar-optimization-schedule",
    solarOptimizationScheduleConfigurationSchema,
  );

  return <HomeView schedule={schedule} />;
}
