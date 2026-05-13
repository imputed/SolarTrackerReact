import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import type { ApproveSoCDevicePairingFormValues } from "@/lib/schemas";
import { pairingsApi } from "./api";

const POLL_INTERVAL_MS = 5_000;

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
      queryClient.invalidateQueries({ queryKey: queryKeys.pairings.all });
    },
  });
}

export function useDenyPairing() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (userCode: string) => pairingsApi.deny(userCode),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: queryKeys.pairings.all });
    },
  });
}
