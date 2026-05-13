import { apiClient } from "@/api/client";
import type { SolarOptimizationScheduleConfiguration } from "@/lib/schemas";

export const settingsApi = {
  getSchedule: async (): Promise<SolarOptimizationScheduleConfiguration> => {
    const { data } = await apiClient.get<SolarOptimizationScheduleConfiguration>(
      "/solar-optimization-schedule",
    );
    return data;
  },

  updateSchedule: async (
    config: SolarOptimizationScheduleConfiguration,
  ): Promise<SolarOptimizationScheduleConfiguration> => {
    const { data } = await apiClient.put<SolarOptimizationScheduleConfiguration>(
      "/solar-optimization-schedule",
      config,
    );
    return data;
  },
};
