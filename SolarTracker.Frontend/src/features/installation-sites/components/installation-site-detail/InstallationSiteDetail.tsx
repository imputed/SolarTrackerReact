"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Button } from "@/components/ui/button";
import { Card, CardContent } from "@/components/ui/card";
import { CurrentCountButton } from "@/features/installation-sites/components/installation-site-detail/components/current-count-button/CurrentCountButton";
import { MotorCountButton } from "@/features/installation-sites/components/installation-site-detail/components/motor-count-button/MotorCountButton";
import { TiltCountButton } from "@/features/installation-sites/components/installation-site-detail/components/tilt-count-button/TiltCountButton";
import { groupHardwareByType } from "@/features/installation-sites/components/installation-site-detail/functions/group-hardware-by-type";
import { sensorTypeSummary } from "@/features/installation-sites/components/installation-site-detail/functions/sensor-type-summary";
import { formatOptionalDegrees } from "@/features/installation-sites/functions/format-optional-degrees";
import { formatOptionalMilliamps } from "@/features/installation-sites/functions/format-optional-milliamps";
import { formatSolarPanelPairingName } from "@/features/installation-sites/functions/format-solar-panel-pairing-name";
import type { InstallationSiteDetailProps } from "@/types/installation-sites/installation-site-detail-props";

export function InstallationSiteDetail({
  siteQuery,
  pairingDeviceName,
  isSelectedSiteConnected,
  selectedPanelId,
  selectedPanel,
  onSelectPanel,
  panelInstrumentationReading,
  panelInstrumentationMessage,
  isLiveMeasurementDisabled,
  onReadPanelInstrumentation,
  linearMotorMessage,
  linearMotorPendingCommands,
  linearMotorCooldowns,
  activeLinearMotors,
  onLinearMotorMove,
  onLinearMotorStop,
}: InstallationSiteDetailProps) {
  const isSensorReadDisabled = isLiveMeasurementDisabled || !isSelectedSiteConnected;

  return (
<Card>
  <CardContent className="space-y-4 pt-6">
    {siteQuery.isLoading ? (
      <LoadingSpinner />
    ) : siteQuery.isError ? (
      <ErrorState
        message={siteQuery.error.message}
        onRetry={() => {
          void siteQuery.refetch();
        }}
      />
    ) : siteQuery.data ? (
      <>
        <div className="space-y-3">
          <div>
            <h3 className="font-semibold">Solarpanels</h3>
            <p className="text-sm text-muted-foreground">
              {siteQuery.data.solarPanels.length} verknüpfte Panels
            </p>
          </div>

          {siteQuery.data.solarPanels.length > 0 ? (
            <div className="overflow-hidden rounded-md border">
              <table className="w-full text-sm">
                <thead>
                  <tr className="border-b bg-muted/50">
                    <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                      Panel
                    </th>
                    <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                      Motoren
                    </th>
                    <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                      Neigungssensor
                    </th>
                    <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                      Stromsensor
                    </th>
                  </tr>
                </thead>
                <tbody>
                  {siteQuery.data.solarPanels.map((panel) => (
                    <tr
                      key={panel.id}
                      className={`border-b last:border-0 transition-colors ${
                        selectedPanelId === panel.id ? "bg-muted" : "hover:bg-muted/40"
                      }`}
                    >
                      <td
                        className="cursor-pointer px-4 py-3 font-medium hover:bg-muted/40"
                        onClick={() => onSelectPanel(panel.id)}
                      >
                        {formatSolarPanelPairingName(panel.id, pairingDeviceName)}
                      </td>
                      <td className="px-4 py-3">
                        <MotorCountButton entries={groupHardwareByType(panel.linearMotors)} />
                      </td>
                      <td className="px-4 py-3">
                        <TiltCountButton entries={sensorTypeSummary(panel.tiltMeasuringUnit)} />
                      </td>
                      <td className="px-4 py-3">
                        <CurrentCountButton
                          entries={sensorTypeSummary(panel.currentMeasuringUnit)}
                        />
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : (
            <EmptyState message="Diesem Installationsort sind noch keine Panels zugeordnet." />
          )}
        </div>

        {selectedPanel && (
          <div className="space-y-4">
            <div className="grid gap-4 md:grid-cols-2">
              <div className="rounded-md border p-4">
                <div className="flex items-start justify-between gap-3">
                  <p className="text-sm text-muted-foreground">Neigungssensor</p>
                  {selectedPanel.tiltMeasuringUnit && (
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      disabled={isSensorReadDisabled}
                      onClick={onReadPanelInstrumentation}
                    >
                      Wert abrufen
                    </Button>
                  )}
                </div>
                {selectedPanel.tiltMeasuringUnit ? (
                  <div className="mt-1 space-y-1">
                    <p className="font-semibold">
                      {selectedPanel.tiltMeasuringUnit.name || "nicht gesetzt"}
                    </p>
                    {panelInstrumentationReading && (
                      <p className="text-sm font-medium">
                        {formatOptionalDegrees(panelInstrumentationReading.tiltDegrees)}
                      </p>
                    )}
                  </div>
                ) : (
                  <p className="mt-1 font-semibold">nicht vorhanden</p>
                )}
              </div>
              <div className="rounded-md border p-4">
                <div className="flex items-start justify-between gap-3">
                  <p className="text-sm text-muted-foreground">Stromsensor</p>
                  {selectedPanel.currentMeasuringUnit && (
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      disabled={isSensorReadDisabled}
                      onClick={onReadPanelInstrumentation}
                    >
                      Wert abrufen
                    </Button>
                  )}
                </div>
                {selectedPanel.currentMeasuringUnit ? (
                  <div className="mt-1 space-y-1">
                    <p className="font-semibold">
                      {selectedPanel.currentMeasuringUnit.name || "nicht gesetzt"}
                    </p>
                    {panelInstrumentationReading && (
                      <p className="text-sm font-medium">
                        {formatOptionalMilliamps(
                          panelInstrumentationReading.currentMilliamps
                        )}
                      </p>
                    )}
                  </div>
                ) : (
                  <p className="mt-1 font-semibold">nicht vorhanden</p>
                )}
              </div>
            </div>

            {panelInstrumentationMessage && (
              <p className="text-sm text-muted-foreground">{panelInstrumentationMessage}</p>
            )}

            <div className="space-y-3">
              {linearMotorMessage && (
                <p className="text-sm text-muted-foreground">{linearMotorMessage}</p>
              )}
              {selectedPanel.linearMotors.length > 0 ? (
                (() => {
                  const pendingCommand = linearMotorPendingCommands[selectedPanel.id];
                  const moveDisabled =
                    !isSelectedSiteConnected ||
                    Boolean(pendingCommand) ||
                    Boolean(linearMotorCooldowns[selectedPanel.id]);
                  const stopDisabled =
                    !isSelectedSiteConnected ||
                    pendingCommand === "stop" ||
                    !activeLinearMotors[selectedPanel.id];

                  return (
                    <div>
                      <p className="text-sm text-muted-foreground">Panelsteuerung</p>
                      {!isSelectedSiteConnected && (
                        <p className="mt-1 text-xs text-muted-foreground">
                          Steuerung ist deaktiviert, weil der Installationsort nicht verbunden ist.
                        </p>
                      )}
                      <div className="mt-3 flex flex-wrap gap-2">
                        <Button
                          type="button"
                          variant="outline"
                          size="sm"
                          disabled={moveDisabled}
                          onClick={() => onLinearMotorMove(selectedPanel.id, "move-up")}
                        >
                          {pendingCommand === "move-up" ? "Fährt..." : "Hoch"}
                        </Button>
                        <Button
                          type="button"
                          variant="outline"
                          size="sm"
                          disabled={moveDisabled}
                          onClick={() =>
                            onLinearMotorMove(selectedPanel.id, "move-down")
                          }
                        >
                          {pendingCommand === "move-down" ? "Fährt..." : "Runter"}
                        </Button>
                        <Button
                          type="button"
                          variant="secondary"
                          size="sm"
                          disabled={stopDisabled}
                          onClick={() => onLinearMotorStop(selectedPanel.id, false)}
                        >
                          {pendingCommand === "stop" ? "Stoppt..." : "Stop"}
                        </Button>
                      </div>
                      {activeLinearMotors[selectedPanel.id] && (
                        <p className="mt-2 text-xs text-muted-foreground">
                          Panel aktiv, automatischer Stop nach kurzer Laufzeit.
                        </p>
                      )}
                    </div>
                  );
                })()
              ) : (
                <EmptyState message="Diesem Solarpanel sind noch keine Linearmotoren zugewiesen." />
              )}
            </div>
          </div>
        )}
      </>
    ) : (
      <EmptyState message="Kein Installationsort gefunden." />
    )}
  </CardContent>
</Card>
  );
}
