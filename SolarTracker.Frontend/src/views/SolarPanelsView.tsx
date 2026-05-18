"use client";

import { useEffect, useMemo, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Search } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/States";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import {
  useCreateSolarPanel,
  useDeleteSolarPanel,
  useSolarPanel,
  useSolarPanels,
  useSolarTrackingConfiguration,
  useUpdateSolarPanel,
  useUpdateSolarTrackingConfiguration,
} from "@/features/detection/hooks";
import {
  useInstallationSites,
  useInstallationSitesByIds,
} from "@/features/files/hooks";
import {
  createSolarPanelFormSchema,
  trackingConfigurationFormSchema,
  type CreateSolarPanelFormValues,
  type SolarPanel,
  type TrackingConfigurationFormValues,
} from "@/lib/schemas";

function parsePositiveIntegerParam(value: string | null): number | null {
  if (value === null) {
    return null;
  }
  const parsed = Number.parseInt(value, 10);
  return Number.isInteger(parsed) && parsed > 0 ? parsed : null;
}

export function SolarPanelsView() {
  const searchParams = useSearchParams();
  const initialPanelId = parsePositiveIntegerParam(searchParams.get("panelId"));
  const initialInstallationSiteId = parsePositiveIntegerParam(
    searchParams.get("installationSiteId"),
  );

  const [selectedPanelId, setSelectedPanelId] = useState<number | null>(initialPanelId);
  const [editingPanelId, setEditingPanelId] = useState<number | null>(null);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const installationSitesQuery = useInstallationSites({
    skip: 0,
    take: 100,
  });
  const solarPanelsQuery = useSolarPanels({
    search,
    skip: (page - 1) * pageSize,
    take: pageSize,
  });
  const panelQuery = useSolarPanel(selectedPanelId);
  const trackingConfigurationQuery = useSolarTrackingConfiguration(selectedPanelId);
  const createSolarPanel = useCreateSolarPanel();
  const updateSolarPanel = useUpdateSolarPanel();
  const deleteSolarPanel = useDeleteSolarPanel();
  const updateTrackingConfiguration = useUpdateSolarTrackingConfiguration(selectedPanelId);

  const createForm = useForm<CreateSolarPanelFormValues>({
    resolver: zodResolver(createSolarPanelFormSchema),
    defaultValues: {
      installationSiteId: initialInstallationSiteId ?? 1,
      serialNumber: "",
    },
  });

  const trackingForm = useForm<TrackingConfigurationFormValues>({
    resolver: zodResolver(trackingConfigurationFormSchema),
    defaultValues: {
      positionThresholdDegrees: 1,
      stepDurationMs: 1000,
      maxAdjustmentSteps: 1,
      enabled: true,
    },
  });

  const referencedInstallationSiteIds = useMemo(() => {
    const ids = new Set<number>();

    solarPanelsQuery.data?.forEach((panel) => {
      ids.add(panel.installationSiteId);
    });

    if (panelQuery.data) {
      ids.add(panelQuery.data.installationSiteId);
    }

    return [...ids];
  }, [solarPanelsQuery.data, panelQuery.data]);

  const missingInstallationSiteIds = useMemo(() => {
    if (!installationSitesQuery.data?.length) {
      return referencedInstallationSiteIds;
    }

    return referencedInstallationSiteIds.filter(
      (id) => !installationSitesQuery.data.some((site) => site.id === id)
    );
  }, [installationSitesQuery.data, referencedInstallationSiteIds]);

  const installationSiteDetailQueries = useInstallationSitesByIds(missingInstallationSiteIds);

  const installationSiteNameById = useMemo(() => {
    const siteNames = new Map<number, string>();

    installationSitesQuery.data?.forEach((site) => {
      siteNames.set(site.id, site.name);
    });

    missingInstallationSiteIds.forEach((id, index) => {
      const site = installationSiteDetailQueries[index]?.data;
      if (site) {
        siteNames.set(id, site.name);
      }
    });

    return siteNames;
  }, [installationSitesQuery.data, installationSiteDetailQueries, missingInstallationSiteIds]);

  useEffect(() => {
    if (!installationSitesQuery.data?.length) {
      return;
    }

    const selectedSiteId = createForm.getValues("installationSiteId");
    const hasSelectedSite = installationSitesQuery.data.some((site) => site.id === selectedSiteId);

    if (!hasSelectedSite) {
      createForm.setValue("installationSiteId", installationSitesQuery.data[0].id, {
        shouldDirty: false,
        shouldValidate: true,
      });
    }
  }, [installationSitesQuery.data, createForm]);

  useEffect(() => {
    if (!trackingConfigurationQuery.data) {
      return;
    }

    trackingForm.reset({
      positionThresholdDegrees: trackingConfigurationQuery.data.positionThresholdDegrees,
      stepDurationMs: trackingConfigurationQuery.data.stepDurationMs,
      maxAdjustmentSteps: trackingConfigurationQuery.data.maxAdjustmentSteps,
      enabled: trackingConfigurationQuery.data.enabled,
    });
  }, [trackingConfigurationQuery.data, trackingForm]);

  const resetCreateForm = (installationSiteId?: number) => {
    createForm.reset({
      installationSiteId:
        installationSiteId ??
        installationSitesQuery.data?.[0]?.id ??
        createForm.getValues("installationSiteId"),
      serialNumber: "",
    });
  };

  const handleSubmitSolarPanel = (values: CreateSolarPanelFormValues) => {
    if (editingPanelId !== null) {
      updateSolarPanel.mutate(
        { id: editingPanelId, payload: values },
        {
          onSuccess: () => {
            setEditingPanelId(null);
            resetCreateForm();
          },
        },
      );
      return;
    }

    createSolarPanel.mutate(values, {
      onSuccess: (panel) => {
        setSelectedPanelId(panel.id);
        setPage(1);
        resetCreateForm(panel.installationSiteId);
      },
    });
  };

  const handleStartEditSolarPanel = (panel: SolarPanel) => {
    setEditingPanelId(panel.id);
    createForm.reset({
      installationSiteId: panel.installationSiteId,
      serialNumber: panel.serialNumber ?? "",
    });
  };

  const handleCancelEditSolarPanel = () => {
    setEditingPanelId(null);
    resetCreateForm();
  };

  const handleTrackingConfigurationSubmit = (values: TrackingConfigurationFormValues) => {
    updateTrackingConfiguration.mutate(values);
  };

  const handleDeleteSolarPanel = (id: number, label: string) => {
    if (!window.confirm(`Solarpanel ${label} wirklich löschen?`)) {
      return;
    }

    deleteSolarPanel.mutate(id, {
      onSuccess: () => {
        if (editingPanelId === id) {
          handleCancelEditSolarPanel();
        }
        if (selectedPanelId === id) {
          setSelectedPanelId(null);
        }
      },
    });
  };

  const getInstallationSiteLabel = (installationSiteId: number) => {
    return installationSiteNameById.get(installationSiteId) ?? "Standort wird geladen...";
  };

  const installationSites = installationSitesQuery.data;
  const installationSitesPending =
    installationSites === undefined && !installationSitesQuery.isError;
  const hasInstallationSites = (installationSites?.length ?? 0) > 0;
  const installationSiteFormDisabled = installationSitesQuery.isError || !hasInstallationSites;
  const solarPanelsPending = solarPanelsQuery.data === undefined && !solarPanelsQuery.isError;
  const panelPending =
    selectedPanelId !== null && panelQuery.data === undefined && !panelQuery.isError;
  const trackingConfigurationPending =
    selectedPanelId !== null &&
    trackingConfigurationQuery.data === undefined &&
    !trackingConfigurationQuery.isError;

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader title="Solarpanels" description="Konfiguration der Solarpanels">
        <div className="relative">
          <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-muted-foreground" />
          <Input
            className="w-72 pl-8"
            placeholder="Nach Seriennummer suchen..."
            value={search}
            onChange={(event) => {
              setSearch(event.target.value);
              setPage(1);
            }}
          />
        </div>
      </PageHeader>

      <div className="grid gap-6 lg:grid-cols-[380px_minmax(0,1fr)]">
        <Card>
          <CardHeader>
            <CardTitle>
              {editingPanelId !== null ? "Solarpanel bearbeiten" : "Neues Solarpanel anlegen"}
            </CardTitle>
            <CardDescription>
              {editingPanelId !== null
                ? "Bearbeite den Installationsort und die Seriennummer des Panels."
                : "Lege ein neues Solarpanel an."}
            </CardDescription>
          </CardHeader>
          <CardContent>
            <form
              onSubmit={createForm.handleSubmit(handleSubmitSolarPanel)}
              className="space-y-4"
            >
              <div className="space-y-2">
                <Label htmlFor="panel-site-id">Installationsort</Label>
                <select
                  id="panel-site-id"
                  className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
                  {...createForm.register("installationSiteId")}
                  disabled={installationSiteFormDisabled}
                >
                  {installationSitesPending && (
                    <option value="">Installationsorte werden geladen...</option>
                  )}
                  {installationSites?.length === 0 && (
                    <option value="">Keine Installationsorte verfügbar</option>
                  )}
                  {installationSites?.map((site) => (
                    <option key={site.id} value={site.id}>
                      {site.name}
                    </option>
                  ))}
                </select>
                {installationSitesQuery.isError && (
                  <p className="text-xs text-destructive">
                    Installationsorte konnten nicht geladen werden.
                  </p>
                )}
                {hasInstallationSites && (
                  <p className="text-xs text-muted-foreground">
                    Auswahl per Standortname, gespeichert wird weiterhin die zugehörige ID.
                  </p>
                )}
                {createForm.formState.errors.installationSiteId && (
                  <p className="text-xs text-destructive">
                    {createForm.formState.errors.installationSiteId.message}
                  </p>
                )}
              </div>

              <div className="space-y-2">
                <Label htmlFor="panel-serial-number">Seriennummer</Label>
                <Input
                  id="panel-serial-number"
                  {...createForm.register("serialNumber")}
                  placeholder="ST-2026-0001"
                />
              </div>

              <div className="flex gap-2">
                <Button
                  type="submit"
                  className="flex-1"
                  disabled={
                    createSolarPanel.isPending ||
                    updateSolarPanel.isPending ||
                    installationSiteFormDisabled
                  }
                >
                  {editingPanelId !== null
                    ? updateSolarPanel.isPending
                      ? "Wird gespeichert..."
                      : "Änderungen speichern"
                    : createSolarPanel.isPending
                      ? "Wird angelegt..."
                      : "Solarpanel anlegen"}
                </Button>
                {editingPanelId !== null && (
                  <Button
                    type="button"
                    variant="outline"
                    onClick={handleCancelEditSolarPanel}
                    disabled={updateSolarPanel.isPending}
                  >
                    Abbrechen
                  </Button>
                )}
              </div>
            </form>
          </CardContent>
        </Card>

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
                                disabled={updateSolarPanel.isPending}
                                onClick={(event) => {
                                  event.stopPropagation();
                                  handleStartEditSolarPanel(panel);
                                }}
                              >
                                Bearbeiten
                              </Button>
                              <Button
                                type="button"
                                variant="destructive"
                                size="sm"
                                disabled={deleteSolarPanel.isPending}
                                onClick={(event) => {
                                  event.stopPropagation();
                                  handleDeleteSolarPanel(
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
      </div>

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
              onSubmit={trackingForm.handleSubmit(handleTrackingConfigurationSubmit)}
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
                disabled={updateTrackingConfiguration.isPending}
              >
                {updateTrackingConfiguration.isPending
                  ? "Wird gespeichert..."
                  : "Tracking speichern"}
              </Button>
            </form>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
