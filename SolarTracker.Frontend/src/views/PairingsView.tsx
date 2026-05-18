"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Check, KeyRound, X } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/States";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useInstallationSites } from "@/features/files/hooks";
import {
  useApprovePairing,
  useDenyPairing,
  usePendingPairings,
} from "@/features/pairings/hooks";
import {
  approveSoCDevicePairingFormSchema,
  type ApproveSoCDevicePairingFormValues,
  type SoCDevicePairingPending,
} from "@/lib/schemas";

export function PairingsView() {
  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="SoC-Pairings"
        description="Offene Pairing-Anfragen von SoC-Geräten freigeben oder ablehnen. Die Liste aktualisiert sich automatisch."
      />

      <PairingsCard />
    </div>
  );
}

export function PairingsCard() {
  const pendingQuery = usePendingPairings();
  const installationSitesQuery = useInstallationSites({ take: 100 });

  return (
    <Card>
      <CardHeader>
        <CardTitle>SoC-Pairings</CardTitle>
        <CardDescription>
          Offene Pairing-Anfragen von SoC-Geräten freigeben oder ablehnen.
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
        ) : pendingQuery.data && pendingQuery.data.length > 0 ? (
          <div className="grid gap-4">
            {pendingQuery.data.map((pairing) => (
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

type PendingPairingCardProps = {
  pairing: SoCDevicePairingPending;
  installationSites: ReadonlyArray<{ id: number; name: string }>;
  installationSitesLoading: boolean;
  installationSitesError: boolean;
};

function PendingPairingCard({
  pairing,
  installationSites,
  installationSitesLoading,
  installationSitesError,
}: PendingPairingCardProps) {
  const approvePairing = useApprovePairing();
  const denyPairing = useDenyPairing();
  const [serverError, setServerError] = useState<string | null>(null);
  const matchedDevice = pairing.matchedDevice;

  const form = useForm<ApproveSoCDevicePairingFormValues>({
    resolver: zodResolver(approveSoCDevicePairingFormSchema),
    defaultValues: {
      installationSiteId: matchedDevice?.installationSiteId ?? installationSites[0]?.id ?? 0,
      name: matchedDevice?.name ?? "",
    },
  });

  const handleApprove = (values: ApproveSoCDevicePairingFormValues) => {
    setServerError(null);
    approvePairing.mutate(
      { userCode: pairing.userCode, body: values },
      {
        onError: (error) => {
          setServerError(error instanceof Error ? error.message : "Freigabe fehlgeschlagen.");
        },
      },
    );
  };

  const handleDeny = () => {
    setServerError(null);
    denyPairing.mutate(pairing.userCode, {
      onError: (error) => {
        setServerError(error instanceof Error ? error.message : "Ablehnung fehlgeschlagen.");
      },
    });
  };

  const expiresAt = new Date(pairing.expiresAt);
  const createdAt = new Date(pairing.createdAt);
  const busy = approvePairing.isPending || denyPairing.isPending;
  const needsInstallationSiteSelection = !matchedDevice;

  return (
    <Card>
      <CardHeader className="flex flex-row items-start justify-between gap-4 space-y-0">
        <div className="space-y-1.5">
          <CardTitle className="flex items-center gap-2 text-base">
            <KeyRound className="h-4 w-4 text-primary" />
            <span className="font-mono text-lg tracking-widest">{pairing.formattedUserCode}</span>
          </CardTitle>
          <CardDescription>
            Angefragt {createdAt.toLocaleString("de-DE")} - läuft ab {expiresAt.toLocaleString("de-DE")}
          </CardDescription>
          <CardDescription>
            Hardware {pairing.hardwareConfigurationGuid} mit {pairing.solarModuleCount} Modulen
          </CardDescription>
        </div>
        <Badge variant="secondary">Wartet auf Freigabe</Badge>
      </CardHeader>
      <CardContent>
        <form onSubmit={form.handleSubmit(handleApprove)} className="space-y-4">
          {matchedDevice ? (
            <div className="rounded-md border border-border bg-muted/40 p-4 text-sm">
              <p className="font-medium">Bestehendes Gerät erneut verbinden</p>
              <p className="mt-1 text-muted-foreground">
                {matchedDevice.name} am Installationsort {matchedDevice.installationSiteName}
              </p>
            </div>
          ) : (
            <div className="grid gap-4 md:grid-cols-2">
              <div className="space-y-2">
                <Label htmlFor={`site-${pairing.userCode}`}>Installationsort</Label>
                <select
                  id={`site-${pairing.userCode}`}
                  className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
                  {...form.register("installationSiteId")}
                  disabled={installationSitesLoading || installationSitesError || busy}
                >
                  {installationSitesLoading && (
                    <option value="">Installationsorte werden geladen...</option>
                  )}
                  {!installationSitesLoading && installationSites.length === 0 && (
                    <option value="">Keine Installationsorte verfügbar</option>
                  )}
                  {installationSites.map((site) => (
                    <option key={site.id} value={site.id}>
                      {site.name}
                    </option>
                  ))}
                </select>
                {installationSitesError && (
                  <p className="text-xs text-destructive">
                    Installationsorte konnten nicht geladen werden.
                  </p>
                )}
                {form.formState.errors.installationSiteId && (
                  <p className="text-xs text-destructive">
                    {form.formState.errors.installationSiteId.message}
                  </p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor={`name-${pairing.userCode}`}>Gerätename</Label>
                <Input
                  id={`name-${pairing.userCode}`}
                  placeholder="SoC Dach Südseite"
                  disabled={busy}
                  {...form.register("name")}
                />
                {form.formState.errors.name && (
                  <p className="text-xs text-destructive">{form.formState.errors.name.message}</p>
                )}
              </div>
            </div>
          )}

          {serverError && <p className="text-xs text-destructive">{serverError}</p>}

          <div className="flex flex-wrap justify-end gap-2">
            <Button
              type="button"
              variant="outline"
              className="gap-2"
              disabled={busy}
              onClick={handleDeny}
            >
              <X className="h-4 w-4" />
              {denyPairing.isPending ? "Wird abgelehnt..." : "Ablehnen"}
            </Button>
            <Button
              type="submit"
              className="gap-2"
              disabled={
                busy ||
                (needsInstallationSiteSelection &&
                  (installationSitesLoading ||
                    installationSitesError ||
                    installationSites.length === 0))
              }
            >
              <Check className="h-4 w-4" />
              {approvePairing.isPending
                ? "Wird freigegeben..."
                : matchedDevice
                  ? "Erneut verbinden"
                  : "Freigeben"}
            </Button>
          </div>
        </form>
      </CardContent>
    </Card>
  );
}
