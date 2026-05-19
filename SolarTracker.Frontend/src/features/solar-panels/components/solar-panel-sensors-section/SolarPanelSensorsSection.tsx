"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import type { SolarPanelSensorsSectionProps } from "@/types/solar-panels/sensors-section-props";

export function SolarPanelSensorsSection({
  selectedPanelId,
  panelPending,
  panelQuery,
}: SolarPanelSensorsSectionProps) {
  return (
<div className="grid gap-6 xl:grid-cols-2">
  <Card>
    <CardHeader>
      <CardTitle>Neigungssensor</CardTitle>
      <CardDescription>Verwalte den Neigungssensor des ausgewählten Panels.</CardDescription>
    </CardHeader>
    <CardContent className="space-y-4">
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
          {panelQuery.data.tiltMeasuringUnit ? (
            <div className="rounded-md border p-4">
              <p className="text-sm text-muted-foreground">Name</p>
              <p className="mt-1 font-semibold">
                {panelQuery.data.tiltMeasuringUnit.name || "nicht gesetzt"}
              </p>
            </div>
          ) : (
            <EmptyState message="Neigungssensoren werden durch SoC-Pairing angelegt." />
          )}
        </>
      ) : (
        <EmptyState message="Kein Solarpanel gefunden." />
      )}
    </CardContent>
  </Card>

  <Card>
    <CardHeader>
      <CardTitle>Stromsensor</CardTitle>
      <CardDescription>Verwalte den Stromsensor des ausgewählten Panels.</CardDescription>
    </CardHeader>
    <CardContent className="space-y-4">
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
          {panelQuery.data.currentMeasuringUnit ? (
            <div className="rounded-md border p-4">
              <p className="text-sm text-muted-foreground">Name</p>
              <p className="mt-1 font-semibold">
                {panelQuery.data.currentMeasuringUnit.name || "nicht gesetzt"}
              </p>
            </div>
          ) : (
            <EmptyState message="Stromsensoren werden durch SoC-Pairing angelegt." />
          )}
        </>
      ) : (
        <EmptyState message="Kein Solarpanel gefunden." />
      )}
    </CardContent>
  </Card>
</div>
  );
}
