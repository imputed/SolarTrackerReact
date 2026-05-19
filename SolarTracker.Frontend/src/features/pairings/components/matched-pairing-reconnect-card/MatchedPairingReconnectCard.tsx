"use client";

import { Check, KeyRound } from "lucide-react";
import { LoadingSpinner } from "@/components/shared/states/States";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { useApprovePairing } from "@/features/pairings/hooks";
import type { MatchedPairingReconnectCardProps } from "@/types/pairings/matched-pairing-reconnect-card";

export function MatchedPairingReconnectCard({
  pairing,
  busy,
  errorMessage,
}: MatchedPairingReconnectCardProps) {
  const approvePairing = useApprovePairing();
  const matchedDevice = pairing.matchedDevice;
  if (!matchedDevice) {
    return null;
  }

  const handleRetry = () => {
    approvePairing.mutate({
      userCode: pairing.userCode,
      body: {
        installationSiteId: matchedDevice.installationSiteId,
        name: matchedDevice.name,
      },
    });
  };

  return (
    <Card>
      <CardHeader className="flex flex-row items-start justify-between gap-4 space-y-0">
        <div className="space-y-1.5">
          <CardTitle className="flex items-center gap-2 text-base">
            <KeyRound className="h-4 w-4 text-primary" />
            <span className="font-mono text-lg tracking-widest">{pairing.formattedUserCode}</span>
          </CardTitle>
          <CardDescription>
            {matchedDevice.name} am Installationsort {matchedDevice.installationSiteName}
          </CardDescription>
        </div>
        <Badge variant="secondary">{busy ? "Wird verbunden" : "Erneut verbinden"}</Badge>
      </CardHeader>
      <CardContent className="space-y-3">
        {busy ? (
          <LoadingSpinner text="Bekanntes Gerät wird erneut verbunden..." />
        ) : (
          <p className="text-sm text-muted-foreground">
            Pairing wird ohne Rückfrage freigegeben, sobald die Verbindung bereit ist.
          </p>
        )}
        {errorMessage && (
          <>
            <p className="text-xs text-destructive">{errorMessage}</p>
            <div className="flex justify-end">
              <Button
                type="button"
                className="gap-2"
                disabled={approvePairing.isPending}
                onClick={handleRetry}
              >
                <Check className="h-4 w-4" />
                {approvePairing.isPending ? "Wird verbunden..." : "Erneut versuchen"}
              </Button>
            </div>
          </>
        )}
      </CardContent>
    </Card>
  );
}
