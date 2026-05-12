import { useEffect, useState } from "react";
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
  useSolarPanel,
  useSolarPanels,
  useSolarPanelOptimizationState,
  useSolarTrackingConfiguration,
  useUpdateSolarPanelOptimizationState,
  useUpdateSolarTrackingConfiguration,
} from "@/features/detection/hooks";
import {
  createSolarPanelFormSchema,
  trackingConfigurationFormSchema,
  type CreateSolarPanelFormValues,
  type TrackingConfigurationFormValues,
} from "@/lib/schemas";

export function DetectionsPage() {
  const [selectedPanelId, setSelectedPanelId] = useState<number | null>(null);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const solarPanelsQuery = useSolarPanels({
    search,
    skip: (page - 1) * pageSize,
    take: pageSize,
  });
  const panelQuery = useSolarPanel(selectedPanelId);
  const trackingConfigurationQuery = useSolarTrackingConfiguration(selectedPanelId);
  const optimizationStateQuery = useSolarPanelOptimizationState(selectedPanelId);
  const createSolarPanel = useCreateSolarPanel();
  const updateTrackingConfiguration = useUpdateSolarTrackingConfiguration(selectedPanelId);
  const updateOptimizationState = useUpdateSolarPanelOptimizationState(selectedPanelId);

  const createForm = useForm<CreateSolarPanelFormValues>({
    resolver: zodResolver(createSolarPanelFormSchema),
    defaultValues: {
      installationSiteId: 1,
      serialNumber: "",
    },
  });

  const trackingForm = useForm<TrackingConfigurationFormValues>({
    resolver: zodResolver(trackingConfigurationFormSchema),
    defaultValues: {
      positionThresholdDegrees: 1,
      stepDurationMs: 1000,
      maxAdjustmentSteps: 1,
    },
  });

  useEffect(() => {
    if (!trackingConfigurationQuery.data) {
      return;
    }

    trackingForm.reset({
      positionThresholdDegrees: trackingConfigurationQuery.data.positionThresholdDegrees,
      stepDurationMs: trackingConfigurationQuery.data.stepDurationMs,
      maxAdjustmentSteps: trackingConfigurationQuery.data.maxAdjustmentSteps,
    });
  }, [trackingConfigurationQuery.data, trackingForm]);

  const handleCreate = (values: CreateSolarPanelFormValues) => {
    createSolarPanel.mutate(values, {
      onSuccess: (panel) => {
        setSelectedPanelId(panel.id);
        setPage(1);
        createForm.reset({
          installationSiteId: panel.installationSiteId,
          serialNumber: "",
        });
      },
    });
  };

  const handleTrackingConfigurationSubmit = (values: TrackingConfigurationFormValues) => {
    updateTrackingConfiguration.mutate(values);
  };

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="Solarpanels"
        description="Solarpanels laden und die panelbezogene Konfiguration mit dem Backend synchronisieren."
      >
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
            <CardTitle>Neues Solarpanel anlegen</CardTitle>
            <CardDescription>
              Erstellt einen Datensatz ueber <code>POST /api/solar-panels/</code>.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <form onSubmit={createForm.handleSubmit(handleCreate)} className="space-y-4">
              <div className="space-y-2">
                <Label htmlFor="panel-site-id">Installationsort-ID</Label>
                <Input
                  id="panel-site-id"
                  type="number"
                  {...createForm.register("installationSiteId")}
                />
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

              <Button type="submit" className="w-full" disabled={createSolarPanel.isPending}>
                {createSolarPanel.isPending ? "Wird angelegt..." : "Solarpanel anlegen"}
              </Button>
            </form>
          </CardContent>
        </Card>

        <div className="space-y-6">
          <Card>
            <CardHeader>
              <CardTitle>Liste ueber Analyze</CardTitle>
              <CardDescription>
                Diese Liste kommt aus <code>POST /api/solar-panels/analyze</code>.
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {solarPanelsQuery.isLoading ? (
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
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Panel</th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Standort</th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Seriennummer</th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Motoren</th>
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
                              {panel.installationSiteId}
                            </td>
                            <td className="px-4 py-3 text-muted-foreground">
                              {panel.serialNumber || "nicht gesetzt"}
                            </td>
                            <td className="px-4 py-3 text-muted-foreground">
                              {panel.linearMotors.length}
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
                        Zurueck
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

          <Card>
            <CardHeader>
              <CardTitle>Geladenes Solarpanel</CardTitle>
              <CardDescription>
                Details kommen von <code>GET /api/solar-panels/{"{id}"}</code>.
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {selectedPanelId === null ? (
                <EmptyState message="Noch kein Solarpanel ausgewaehlt." />
              ) : panelQuery.isLoading ? (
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
                  <div className="grid gap-4 md:grid-cols-3">
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Panel-ID</p>
                      <p className="mt-1 font-semibold">{panelQuery.data.id}</p>
                    </div>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Installationsort-ID</p>
                      <p className="mt-1 font-semibold">{panelQuery.data.installationSiteId}</p>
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
                      <p className="text-sm text-muted-foreground">Tilt Measuring Unit</p>
                      <p className="mt-1 font-semibold">
                        {panelQuery.data.tiltMeasuringUnit?.name ||
                          panelQuery.data.tiltMeasuringUnit?.id ||
                          "nicht vorhanden"}
                      </p>
                    </div>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Current Measuring Unit</p>
                      <p className="mt-1 font-semibold">
                        {panelQuery.data.currentMeasuringUnit?.name ||
                          panelQuery.data.currentMeasuringUnit?.id ||
                          "nicht vorhanden"}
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
                <CardTitle>Tracking-Konfiguration</CardTitle>
                <CardDescription>
                  Aktualisiert <code>PUT /api/solar-panels/{"{id}"}/tracking-configuration/</code>.
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-4">
                {selectedPanelId === null ? (
                  <EmptyState message="Bitte zuerst ein Solarpanel laden." />
                ) : trackingConfigurationQuery.isLoading ? (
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

            <Card>
              <CardHeader>
                <CardTitle>Optimierungsstatus</CardTitle>
                <CardDescription>
                  Liest und aktualisiert <code>/optimization-state</code> fuer das geladene Panel.
                </CardDescription>
              </CardHeader>
              <CardContent className="space-y-4">
                {selectedPanelId === null ? (
                  <EmptyState message="Bitte zuerst ein Solarpanel laden." />
                ) : optimizationStateQuery.isLoading ? (
                  <LoadingSpinner />
                ) : optimizationStateQuery.isError ? (
                  <ErrorState
                    message={optimizationStateQuery.error.message}
                    onRetry={() => {
                      void optimizationStateQuery.refetch();
                    }}
                  />
                ) : optimizationStateQuery.data ? (
                  <>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Aktueller Status</p>
                      <p className="mt-1 font-semibold">
                        {optimizationStateQuery.data.isEnabled ? "Aktiviert" : "Deaktiviert"}
                      </p>
                    </div>
                    <Button
                      className="w-full"
                      variant={optimizationStateQuery.data.isEnabled ? "outline" : "default"}
                      disabled={updateOptimizationState.isPending}
                      onClick={() =>
                        updateOptimizationState.mutate(!optimizationStateQuery.data.isEnabled)
                      }
                    >
                      {updateOptimizationState.isPending
                        ? "Wird aktualisiert..."
                        : optimizationStateQuery.data.isEnabled
                          ? "Optimierung deaktivieren"
                          : "Optimierung aktivieren"}
                    </Button>
                  </>
                ) : (
                  <EmptyState message="Kein Optimierungsstatus verfuegbar." />
                )}
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </div>
  );
}
