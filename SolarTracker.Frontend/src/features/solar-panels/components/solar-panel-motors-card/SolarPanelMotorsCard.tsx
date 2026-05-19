"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import type { SolarPanelMotorsCardProps } from "@/types/solar-panels/motors-card-props";

export function SolarPanelMotorsCard({
  selectedPanelId,
  panelPending,
  panelQuery,
}: SolarPanelMotorsCardProps) {
  return (
<Card>
  <CardHeader>
    <CardTitle>Linearmotoren</CardTitle>
    <CardDescription>
      Verwalte die Linearmotoren des ausgewählten Solarpanels.
    </CardDescription>
  </CardHeader>
  <CardContent className="space-y-6">
    {selectedPanelId === null ? (
      <EmptyState message="Bitte zuerst ein Solarpanel auswählen." />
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
        {panelQuery.data.linearMotors.length > 0 ? (
          <div className="space-y-3">
            {panelQuery.data.linearMotors.map((motor) => (
              <div key={motor.ordinal} className="grid gap-3 rounded-md border p-4 md:grid-cols-2">
                <div>
                  <p className="text-sm text-muted-foreground">
                    Linearmotor {motor.ordinal}
                  </p>
                  <p className="mt-1 font-semibold">{motor.name || "nicht gesetzt"}</p>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <EmptyState message="Diesem Solarpanel sind noch keine Linearmotoren zugewiesen." />
        )}

        {panelQuery.data.linearMotors.length > 0 && (
          <p className="text-sm text-muted-foreground">
            Linearmotoren werden durch SoC-Pairing angelegt.
          </p>
        )}
      </>
    ) : (
      <EmptyState message="Kein Solarpanel gefunden." />
    )}
  </CardContent>
</Card>
  );
}
