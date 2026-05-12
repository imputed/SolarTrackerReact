import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import { settingsApi } from "./api";
import type { SolarOptimizationScheduleConfiguration } from "@/lib/schemas";

export function useOptimizationSchedule() {
  return useQuery({
    queryKey: queryKeys.configuration.schedule(),
    queryFn: settingsApi.getSchedule,
  });
}

export function useUpdateOptimizationSchedule() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (config: SolarOptimizationScheduleConfiguration) =>
      settingsApi.updateSchedule(config),
    onSuccess: (data) => {
      queryClient.setQueryData(queryKeys.configuration.schedule(), data);
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}
