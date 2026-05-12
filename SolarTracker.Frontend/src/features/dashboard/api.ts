import { apiClient, getApiBaseUrl } from "@/api/client";
import type { SolarOptimizationScheduleConfiguration } from "@/lib/schemas";

export interface DashboardOverview {
  apiBaseUrl: string;
  optimizationSchedule: SolarOptimizationScheduleConfiguration;
}

export const dashboardApi = {
  getOverview: async (): Promise<DashboardOverview> => {
    const { data } = await apiClient.get<SolarOptimizationScheduleConfiguration>(
      "/solar-optimization-schedule/"
    );

    return {
      apiBaseUrl: getApiBaseUrl(),
      optimizationSchedule: data,
    };
  },
};
