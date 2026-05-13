import { useQuery } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import { socDevicesApi } from "./api";

const POLL_INTERVAL_MS = 5_000;

export function useSoCDevices() {
  return useQuery({
    queryKey: queryKeys.socDevices.list(),
    queryFn: socDevicesApi.list,
    refetchInterval: POLL_INTERVAL_MS,
    refetchIntervalInBackground: false,
  });
}
