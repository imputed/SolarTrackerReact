"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import type { SolarPanelTrackingCardProps } from "@/types/solar-panels/tracking-card-props";

export function SolarPanelTrackingCard({
  selectedPanelId,
  trackingConfigurationPending,
  trackingConfigurationQuery,
  trackingForm,
  onTrackingConfigurationSubmit,
  updateTrackingConfigurationPending,
}: SolarPanelTrackingCardProps) {
  return (
<Card>
  <CardHeader>
    <CardTitle>Tracking-Konfiguration</CardTitle>
    <CardDescription>
      Steuert Schwellwert, Schrittlaenge und Aktivierung der automatischen Nachfuehrung.
    </CardDescription>
  </CardHeader>
  <CardContent className="space-y-4">
    {selectedPanelId === null ? (
      <EmptyState message="Bitte zuerst ein Solarpanel laden." />
    ) : trackingConfigurationPending ? (
      <LoadingSpinner />
    ) : trackingConfigurationQuery.isError ? (
      <ErrorState
        message={trackingConfigurationQuery.error.message}
        onRetry={() => {
          void trackingConfigurationQuery.refetch();
        }}
      />
    ) : (
      <form
        onSubmit={trackingForm.handleSubmit(onTrackingConfigurationSubmit)}
        className="space-y-4"
      >
        <div className="grid gap-4 md:grid-cols-3">
          <div className="space-y-2">
            <Label htmlFor="position-threshold">Position Threshold (Grad)</Label>
            <Input
              id="position-threshold"
              type="number"
              step="0.1"
              {...trackingForm.register("positionThresholdDegrees")}
            />
          </div>

          <div className="space-y-2">
            <Label htmlFor="step-duration">Step Duration (ms)</Label>
            <Input
              id="step-duration"
              type="number"
              {...trackingForm.register("stepDurationMs")}
            />
          </div>

          <div className="space-y-2">
            <Label htmlFor="max-adjustment-steps">Max Adjustment Steps</Label>
            <Input
              id="max-adjustment-steps"
              type="number"
              {...trackingForm.register("maxAdjustmentSteps")}
            />
          </div>
        </div>

        <label
          htmlFor="tracking-enabled"
          className="flex items-center gap-3 rounded-md border p-4"
        >
          <input
            id="tracking-enabled"
            type="checkbox"
            className="h-4 w-4 rounded border-input"
            {...trackingForm.register("enabled")}
          />
          <span className="flex flex-col">
            <span className="font-semibold">Automatische Optimierung aktiv</span>
            <span className="text-xs text-muted-foreground">
              Steuert, ob der Hintergrund-Job dieses Panel auf den Tagessollwert nachfuehrt.
            </span>
          </span>
        </label>

        <Button
          type="submit"
          className="w-full"
          disabled={updateTrackingConfigurationPending}
        >
          {updateTrackingConfigurationPending
            ? "Wird gespeichert..."
            : "Tracking speichern"}
        </Button>
      </form>
    )}
  </CardContent>
</Card>
  );
}
