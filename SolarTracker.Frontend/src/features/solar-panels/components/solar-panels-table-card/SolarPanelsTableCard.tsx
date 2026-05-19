"use client";

import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import type { SolarPanelsTableCardProps } from "@/types/solar-panels/solar-panels-table-card-props";

export function SolarPanelsTableCard(props: SolarPanelsTableCardProps) {
  const {
    solarPanelsQuery,
    solarPanelsPending,
    page,
    pageSize,
    search,
    setPage,
    selectedPanelId,
    setSelectedPanelId,
    getInstallationSiteLabel,
    onStartEditSolarPanel,
    onDeleteSolarPanel,
    updateSolarPanelPending,
    deleteSolarPanelPending,
  } = props;
  return (
<Card>
  <CardHeader>
    <CardTitle>Solarpanels</CardTitle>
    <CardDescription>Alle vorhandenen Solarpanels im Überblick.</CardDescription>
  </CardHeader>
  <CardContent className="space-y-4">
    {solarPanelsPending ? (
      <LoadingSpinner />
    ) : solarPanelsQuery.isError ? (
      <ErrorState
        message={solarPanelsQuery.error.message}
        onRetry={() => {
          void solarPanelsQuery.refetch();
        }}
      />
    ) : solarPanelsQuery.data && solarPanelsQuery.data.length > 0 ? (
      <>
        <div className="overflow-hidden rounded-md border">
          <table className="w-full text-sm">
            <thead>
              <tr className="border-b bg-muted/50">
                <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                  Panel
                </th>
                <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                  Standort
                </th>
                <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                  Seriennummer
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
                <th className="px-4 py-3 text-right font-medium text-muted-foreground">
                  Aktionen
                </th>
              </tr>
            </thead>
            <tbody>
              {solarPanelsQuery.data.map((panel) => (
                <tr
                  key={panel.id}
                  className={`border-b last:border-0 cursor-pointer transition-colors ${
                    selectedPanelId === panel.id ? "bg-muted" : "hover:bg-muted/40"
                  }`}
                  onClick={() => setSelectedPanelId(panel.id)}
                >
                  <td className="px-4 py-3 font-medium">#{panel.id}</td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {getInstallationSiteLabel(panel.installationSiteId)}
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {panel.serialNumber || "nicht gesetzt"}
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {panel.linearMotors.length}
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {panel.tiltMeasuringUnit ? 1 : 0}
                  </td>
                  <td className="px-4 py-3 text-muted-foreground">
                    {panel.currentMeasuringUnit ? 1 : 0}
                  </td>
                  <td className="px-4 py-3 text-right">
                    <div className="flex justify-end gap-2">
                      <Button
                        type="button"
                        variant="outline"
                        size="sm"
                        disabled={updateSolarPanelPending}
                        onClick={(event) => {
                          event.stopPropagation();
                          onStartEditSolarPanel(panel);
                        }}
                      >
                        Bearbeiten
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        size="sm"
                        disabled={deleteSolarPanelPending}
                        onClick={(event) => {
                          event.stopPropagation();
                          onDeleteSolarPanel(
                            panel.id,
                            panel.serialNumber
                              ? `"${panel.serialNumber}"`
                              : `#${panel.id}`,
                          );
                        }}
                      >
                        Löschen
                      </Button>
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <div className="flex items-center justify-between text-sm text-muted-foreground">
          <span>
            Seite {page}
            {search ? ` - Filter: "${search}"` : ""}
          </span>
          <div className="flex gap-2">
            <Button
              variant="outline"
              size="sm"
              disabled={page === 1}
              onClick={() => setPage((current) => current - 1)}
            >
              Zurück
            </Button>
            <Button
              variant="outline"
              size="sm"
              disabled={solarPanelsQuery.data.length < pageSize}
              onClick={() => setPage((current) => current + 1)}
            >
              Weiter
            </Button>
          </div>
        </div>
      </>
    ) : (
      <EmptyState message="Keine Solarpanels gefunden." />
    )}
  </CardContent>
</Card>
  );
}
