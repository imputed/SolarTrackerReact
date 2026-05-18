import { useMutation, useQuery, useQueryClient, type QueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import type { ApproveSoCDevicePairingFormValues } from "@/lib/schemas";
import { pairingsApi } from "./api";

const POLL_INTERVAL_MS = 5_000;

function invalidatePairingAffectedQueries(queryClient: QueryClient) {
  return Promise.all([
    queryClient.invalidateQueries({ queryKey: queryKeys.pairings.all }),
    queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all }),
    queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all }),
    queryClient.invalidateQueries({ queryKey: queryKeys.socDevices.all }),
    queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all }),
  ]);
}

export function usePendingPairings() {
  return useQuery({
    queryKey: queryKeys.pairings.pending(),
    queryFn: pairingsApi.listPending,
    refetchInterval: POLL_INTERVAL_MS,
    refetchIntervalInBackground: false,
  });
}

export function useApprovePairing() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({
      userCode,
      body,
    }: {
      userCode: string;
      body: ApproveSoCDevicePairingFormValues;
    }) => pairingsApi.approve(userCode, body),
    onSuccess: () => {
      return invalidatePairingAffectedQueries(queryClient);
    },
  });
}

export function useDenyPairing() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (userCode: string) => pairingsApi.deny(userCode),
    onSuccess: () => {
      return invalidatePairingAffectedQueries(queryClient);
    },
  });
}
