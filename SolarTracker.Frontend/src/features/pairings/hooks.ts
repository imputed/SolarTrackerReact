import { useEffect, useRef, useState } from "react";
import { useMutation, useQuery, useQueryClient, type QueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import type {
  ApproveSoCDevicePairingFormValues,
  SoCDevicePairingPending,
} from "@/lib/schemas";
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

export function useAutoApproveMatchedPairings(
  pending: SoCDevicePairingPending[] | undefined,
) {
  const { mutate } = useApprovePairing();
  const attemptedRef = useRef(new Set<string>());
  const [reconnectingUserCodes, setReconnectingUserCodes] = useState<ReadonlySet<string>>(
    () => new Set(),
  );
  const [reconnectErrors, setReconnectErrors] = useState<ReadonlyMap<string, string>>(
    () => new Map(),
  );

  useEffect(() => {
    if (!pending) {
      return;
    }

    for (const pairing of pending) {
      const matchedDevice = pairing.matchedDevice;
      if (!matchedDevice) {
        continue;
      }
      if (attemptedRef.current.has(pairing.userCode)) {
        continue;
      }

      attemptedRef.current.add(pairing.userCode);
      setReconnectingUserCodes((previous) => new Set(previous).add(pairing.userCode));
      setReconnectErrors((previous) => {
        if (!previous.has(pairing.userCode)) {
          return previous;
        }
        const next = new Map(previous);
        next.delete(pairing.userCode);
        return next;
      });

      mutate(
        {
          userCode: pairing.userCode,
          body: {
            installationSiteId: matchedDevice.installationSiteId,
            name: matchedDevice.name,
          },
        },
        {
          onError: (error) => {
            attemptedRef.current.delete(pairing.userCode);
            const message =
              error instanceof Error ? error.message : "Erneut verbinden fehlgeschlagen.";
            setReconnectErrors((previous) => new Map(previous).set(pairing.userCode, message));
          },
          onSettled: () => {
            setReconnectingUserCodes((previous) => {
              const next = new Set(previous);
              next.delete(pairing.userCode);
              return next;
            });
          },
        },
      );
    }
  }, [pending, mutate]);

  return { reconnectingUserCodes, reconnectErrors };
}
