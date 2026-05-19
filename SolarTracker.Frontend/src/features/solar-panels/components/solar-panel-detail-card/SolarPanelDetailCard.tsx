"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import type { SolarPanelDetailCardProps } from "@/types/solar-panels/detail-card-props";

export function SolarPanelDetailCard({
  selectedPanelId,
  panelPending,
  panelQuery,
  getInstallationSiteLabel,
}: SolarPanelDetailCardProps) {
  return (
<Card>
  <CardHeader>
    <CardTitle>Ausgewähltes Solarpanel</CardTitle>
    <CardDescription>Details und zugeordnete Komponenten.</CardDescription>
  </CardHeader>
  <CardContent className="space-y-4">
    {selectedPanelId === null ? (
      <EmptyState message="Noch kein Solarpanel ausgewählt." />
    ) : panelPending ? (
      <LoadingSpinner />
    ) : panelQuery.isError ? (
      <ErrorState
        message={panelQuery.error.message}
        onRetry={() => {
          void panelQuery.refetch();
        }}
      />
    ) : panelQuery.data ? (
      <>
        <div className="grid gap-4 md:grid-cols-2">
          <div className="rounded-md border p-4">
            <p className="text-sm text-muted-foreground">Installationsort</p>
            <p className="mt-1 font-semibold">
              {getInstallationSiteLabel(panelQuery.data.installationSiteId)}
            </p>
          </div>
          <div className="rounded-md border p-4">
            <p className="text-sm text-muted-foreground">Seriennummer</p>
            <p className="mt-1 font-semibold">
              {panelQuery.data.serialNumber || "nicht gesetzt"}
            </p>
          </div>
        </div>

        <div className="grid gap-4 md:grid-cols-3">
          <div className="rounded-md border p-4">
            <p className="text-sm text-muted-foreground">Neigungssensor</p>
            <p className="mt-1 font-semibold">
              {panelQuery.data.tiltMeasuringUnit?.name || "nicht vorhanden"}
            </p>
          </div>
          <div className="rounded-md border p-4">
            <p className="text-sm text-muted-foreground">Stromsensor</p>
            <p className="mt-1 font-semibold">
              {panelQuery.data.currentMeasuringUnit?.name || "nicht vorhanden"}
            </p>
          </div>
          <div className="rounded-md border p-4">
            <p className="text-sm text-muted-foreground">Linearmotoren</p>
            <p className="mt-1 font-semibold">{panelQuery.data.linearMotors.length}</p>
          </div>
        </div>
      </>
    ) : (
      <EmptyState message="Kein Solarpanel gefunden." />
    )}
  </CardContent>
</Card>
  );
}
