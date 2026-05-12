import { useQuery } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import { dashboardApi } from "./api";

export function useDashboardOverview() {
  return useQuery({
    queryKey: queryKeys.dashboard.overview(),
    queryFn: dashboardApi.getOverview,
    refetchInterval: 30_000,
  });
}
