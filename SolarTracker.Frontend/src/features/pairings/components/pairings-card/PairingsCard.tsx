"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { useInstallationSites } from "@/features/files/hooks";
import { MatchedPairingReconnectCard } from "@/features/pairings/components/matched-pairing-reconnect-card/MatchedPairingReconnectCard";
import { PendingPairingCard } from "@/features/pairings/components/pending-pairing-card/PendingPairingCard";
import {
  useAutoApproveMatchedPairings,
  usePendingPairings,
} from "@/features/pairings/hooks";
import { partitionPendingPairings } from "@/features/pairings/components/pairings-card/functions/partition-pending-pairings";

export function PairingsCard() {
  const pendingQuery = usePendingPairings();
  const installationSitesQuery = useInstallationSites({ take: 100 });
  const { reconnectingUserCodes, reconnectErrors } = useAutoApproveMatchedPairings(
    pendingQuery.data,
  );
  const { newPairings, reconnectingPairings } = partitionPendingPairings(pendingQuery.data ?? []);
  const hasVisiblePairings = newPairings.length > 0 || reconnectingPairings.length > 0;

  return (
    <Card>
      <CardHeader>
        <CardTitle>SoC-Pairings</CardTitle>
        <CardDescription>
          Neue Pairing-Anfragen freigeben oder ablehnen. Bekannte Geräte verbinden sich automatisch erneut.
        </CardDescription>
      </CardHeader>
      <CardContent>
        {pendingQuery.isLoading ? (
          <LoadingSpinner text="Offene Pairings werden geladen..." />
        ) : pendingQuery.isError ? (
          <ErrorState
            message={pendingQuery.error.message}
            onRetry={() => {
              void pendingQuery.refetch();
            }}
          />
        ) : hasVisiblePairings ? (
          <div className="grid gap-4">
            {reconnectingPairings.map((pairing) => (
              <MatchedPairingReconnectCard
                key={pairing.userCode}
                pairing={pairing}
                busy={reconnectingUserCodes.has(pairing.userCode)}
                errorMessage={reconnectErrors.get(pairing.userCode) ?? null}
              />
            ))}
            {newPairings.map((pairing) => (
              <PendingPairingCard
                key={pairing.userCode}
                pairing={pairing}
                installationSites={installationSitesQuery.data ?? []}
                installationSitesLoading={installationSitesQuery.isLoading}
                installationSitesError={installationSitesQuery.isError}
              />
            ))}
          </div>
        ) : (
          <EmptyState message="Aktuell warten keine SoC-Geräte auf eine Freigabe." />
        )}
      </CardContent>
    </Card>
  );
}
