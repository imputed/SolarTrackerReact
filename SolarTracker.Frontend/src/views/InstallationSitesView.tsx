"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Plus, Search } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/States";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardHeader } from "@/components/ui/card";
import { isApiClientError } from "@/api/client";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import {
  useCreateInstallationSite,
  useDeleteInstallationSite,
  useInstallationSite,
  useInstallationSites,
  useUpdateInstallationSite,
} from "@/features/files/hooks";
import { useLivePanelInstrumentation } from "@/features/instrumentation/hooks";
import { useSoCDevices } from "@/features/soc-devices/hooks";
import {
  createInstallationSiteFormSchema,
  type CreateInstallationSiteFormValues,
  type InstallationSite,
  type LivePanelInstrumentation,
} from "@/lib/schemas";
import { useLinearMotorCommand } from "@/features/linear-motors/hooks";
import type { LinearMotorCommand } from "@/features/linear-motors/api";

const linearMotorCommandCooldownMs = 1_000;
const linearMotorAutoStopMs = 1_000;

type LinearMotorPendingCommands = Partial<Record<number, LinearMotorCommand>>;
type LinearMotorFlags = Partial<Record<number, boolean>>;

function hasConfiguredPairing(site: InstallationSite) {
  return site.solarPanels.some((panel) => panel.hardwareConfigurationGuid.trim().length > 0);
}

function formatRecordedAt(value: string) {
  return new Intl.DateTimeFormat("de-DE", {
    dateStyle: "short",
    timeStyle: "medium",
  }).format(new Date(value));
}

function formatDegrees(value: number) {
  return `${value.toFixed(1)}°`;
}

function formatMilliamps(value: number) {
  return `${value.toFixed(0)} mA`;
}

function formatOptionalDegrees(value: number | null) {
  return value === null ? "nicht verfügbar" : formatDegrees(value);
}

function formatOptionalMilliamps(value: number | null) {
  return value === null ? "nicht verfügbar" : formatMilliamps(value);
}

function formatRateLimitMessage(retryAfter: string | undefined) {
  const seconds = retryAfter ? Number.parseInt(retryAfter, 10) : 1;
  const safeSeconds = Number.isFinite(seconds) && seconds > 0 ? seconds : 1;
  return `Bitte warte ${safeSeconds} Sekunde, bevor du die Live-Messung erneut startest.`;
}

function formatLinearMotorRateLimitMessage(retryAfter: string | undefined) {
  const seconds = retryAfter ? Number.parseInt(retryAfter, 10) : 1;
  const safeSeconds = Number.isFinite(seconds) && seconds > 0 ? seconds : 1;
  return `Bitte warte ${safeSeconds} Sekunde, bevor du diesen Motor erneut bewegst.`;
}

export function InstallationSitesView() {
  const [selectedSiteId, setSelectedSiteId] = useState<number | null>(null);
  const [selectedPanelId, setSelectedPanelId] = useState<number | null>(null);
  const [editingSiteId, setEditingSiteId] = useState<number | null>(null);
  const [siteFormDialogOpen, setSiteFormDialogOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [panelInstrumentationReading, setPanelInstrumentationReading] =
    useState<LivePanelInstrumentation | null>(null);
  const [panelInstrumentationMessage, setPanelInstrumentationMessage] = useState<string | null>(
    null
  );
  const [liveMeasurementCooldown, setLiveMeasurementCooldown] = useState(false);
  const [linearMotorMessage, setLinearMotorMessage] = useState<string | null>(null);
  const [linearMotorPendingCommands, setLinearMotorPendingCommands] =
    useState<LinearMotorPendingCommands>({});
  const [linearMotorCooldowns, setLinearMotorCooldowns] = useState<LinearMotorFlags>({});
  const [activeLinearMotors, setActiveLinearMotors] = useState<LinearMotorFlags>({});
  const liveMeasurementCooldownTimeout = useRef<number | null>(null);
  const linearMotorCooldownTimeouts = useRef<Partial<Record<number, number>>>({});
  const linearMotorAutoStopTimeouts = useRef<Partial<Record<number, number>>>({});
  const pageSize = 10;

  const installationSitesQuery = useInstallationSites({
    search,
    skip: (page - 1) * pageSize,
    take: pageSize,
  });
  const siteQuery = useInstallationSite(selectedSiteId);
  const socDevicesQuery = useSoCDevices();
  const createSite = useCreateInstallationSite();
  const updateSite = useUpdateInstallationSite();
  const deleteSite = useDeleteInstallationSite();
  const livePanelInstrumentation = useLivePanelInstrumentation();
  const linearMotorCommand = useLinearMotorCommand();

  const resetPanelInstrumentation = () => {
    setPanelInstrumentationReading(null);
    setPanelInstrumentationMessage(null);
  };

  useEffect(() => {
    const cooldownTimeouts = linearMotorCooldownTimeouts.current;
    const autoStopTimeouts = linearMotorAutoStopTimeouts.current;

    return () => {
      if (liveMeasurementCooldownTimeout.current !== null) {
        window.clearTimeout(liveMeasurementCooldownTimeout.current);
      }
      Object.values(cooldownTimeouts).forEach((timeoutId) => {
        if (timeoutId !== undefined) {
          window.clearTimeout(timeoutId);
        }
      });
      Object.values(autoStopTimeouts).forEach((timeoutId) => {
        if (timeoutId !== undefined) {
          window.clearTimeout(timeoutId);
        }
      });
    };
  }, []);

  const activePairingSiteIds = useMemo(() => {
    const ids = new Set<number>();
    socDevicesQuery.data?.forEach((device) => {
      if (device.isConnected) {
        ids.add(device.installationSiteId);
      }
    });
    return ids;
  }, [socDevicesQuery.data]);

  const createForm = useForm<CreateInstallationSiteFormValues>({
    resolver: zodResolver(createInstallationSiteFormSchema),
    defaultValues: {
      name: "",
      latitude: 0,
      longitude: 0,
    },
  });

  const resetForm = () => {
    createForm.reset({
      name: "",
      latitude: 0,
      longitude: 0,
    });
  };

  const handleSubmit = (values: CreateInstallationSiteFormValues) => {
    if (editingSiteId !== null) {
      updateSite.mutate(
        { id: editingSiteId, payload: values },
        {
          onSuccess: () => {
            setEditingSiteId(null);
            setSiteFormDialogOpen(false);
            resetForm();
          },
        }
      );
      return;
    }

    createSite.mutate(values, {
      onSuccess: (site) => {
        setSelectedSiteId(site.id);
        setSelectedPanelId(null);
        setPage(1);
        setSiteFormDialogOpen(false);
        resetForm();
      },
    });
  };

  const handleOpenCreate = () => {
    setEditingSiteId(null);
    resetForm();
    setSiteFormDialogOpen(true);
  };

  const handleStartEdit = (site: InstallationSite) => {
    setEditingSiteId(site.id);
    createForm.reset({
      name: site.name,
      latitude: site.latitude,
      longitude: site.longitude,
    });
    setSiteFormDialogOpen(true);
  };

  const handleCancelEdit = () => {
    setEditingSiteId(null);
    setSiteFormDialogOpen(false);
    resetForm();
  };

  const handleSiteFormDialogOpenChange = (open: boolean) => {
    if (!open && isSubmitting) {
      return;
    }

    setSiteFormDialogOpen(open);
    if (!open) {
      setEditingSiteId(null);
      resetForm();
    }
  };

  const handleDelete = (id: number, name: string) => {
    if (!window.confirm(`Installationsort "${name}" wirklich löschen?`)) {
      return;
    }

    deleteSite.mutate(id, {
      onSuccess: () => {
        if (editingSiteId === id) {
          handleCancelEdit();
        }
        if (selectedSiteId === id) {
          setSelectedSiteId(null);
          setSelectedPanelId(null);
        }
      },
    });
  };

  const handleSelectSite = (id: number) => {
    setSelectedSiteId(id);
    setSelectedPanelId(null);
    resetPanelInstrumentation();
  };

  const handleSelectPanel = (id: number) => {
    setSelectedPanelId(id);
    resetPanelInstrumentation();
  };

  const handleReadPanelInstrumentation = () => {
    if (selectedPanelId === null || liveMeasurementCooldown) {
      return;
    }

    setLiveMeasurementCooldown(true);
    if (liveMeasurementCooldownTimeout.current !== null) {
      window.clearTimeout(liveMeasurementCooldownTimeout.current);
    }
    liveMeasurementCooldownTimeout.current = window.setTimeout(() => {
      setLiveMeasurementCooldown(false);
      liveMeasurementCooldownTimeout.current = null;
    }, 1_000);
    setPanelInstrumentationMessage(null);
    livePanelInstrumentation.mutate(selectedPanelId, {
      onSuccess: (reading) => {
        setPanelInstrumentationReading(reading);
        setPanelInstrumentationMessage(
          `Frischer Messwert vom ${formatRecordedAt(reading.timestampUtc)} geladen.`
        );
      },
      onError: (error) => {
        setPanelInstrumentationReading(null);
        setPanelInstrumentationMessage(
          isApiClientError(error) && error.status === 429
            ? formatRateLimitMessage(error.retryAfter)
            : error.message
        );
      },
    });
  };

  const clearLinearMotorPendingCommand = (motorId: number) => {
    setLinearMotorPendingCommands((current) => {
      const next = { ...current };
      delete next[motorId];
      return next;
    });
  };

  const setLinearMotorPendingCommand = (motorId: number, command: LinearMotorCommand) => {
    setLinearMotorPendingCommands((current) => ({
      ...current,
      [motorId]: command,
    }));
  };

  const setLinearMotorActive = (motorId: number, active: boolean) => {
    setActiveLinearMotors((current) => ({
      ...current,
      [motorId]: active,
    }));
  };

  const clearLinearMotorAutoStop = (motorId: number) => {
    const timeoutId = linearMotorAutoStopTimeouts.current[motorId];
    if (timeoutId !== undefined) {
      window.clearTimeout(timeoutId);
      delete linearMotorAutoStopTimeouts.current[motorId];
    }
  };

  const startLinearMotorCooldown = (motorId: number) => {
    const timeoutId = linearMotorCooldownTimeouts.current[motorId];
    if (timeoutId !== undefined) {
      window.clearTimeout(timeoutId);
    }

    setLinearMotorCooldowns((current) => ({
      ...current,
      [motorId]: true,
    }));
    linearMotorCooldownTimeouts.current[motorId] = window.setTimeout(() => {
      setLinearMotorCooldowns((current) => {
        const next = { ...current };
        delete next[motorId];
        return next;
      });
      delete linearMotorCooldownTimeouts.current[motorId];
    }, linearMotorCommandCooldownMs);
  };

  const handleLinearMotorStop = (motorId: number, automatic: boolean) => {
    if (linearMotorPendingCommands[motorId] === "stop") {
      return;
    }

    setLinearMotorPendingCommand(motorId, "stop");
    clearLinearMotorAutoStop(motorId);
    linearMotorCommand.mutate(
      { id: motorId, command: "stop" },
      {
        onSuccess: () => {
          setLinearMotorActive(motorId, false);
          if (!automatic) {
            setLinearMotorMessage("Motor wurde gestoppt.");
          }
        },
        onError: (error) => {
          setLinearMotorMessage(error.message);
        },
        onSettled: () => {
          clearLinearMotorPendingCommand(motorId);
        },
      }
    );
  };

  const scheduleLinearMotorAutoStop = (motorId: number) => {
    clearLinearMotorAutoStop(motorId);
    linearMotorAutoStopTimeouts.current[motorId] = window.setTimeout(() => {
      delete linearMotorAutoStopTimeouts.current[motorId];
      handleLinearMotorStop(motorId, true);
    }, linearMotorAutoStopMs);
  };

  const handleLinearMotorMove = (motorId: number, command: Exclude<LinearMotorCommand, "stop">) => {
    if (linearMotorPendingCommands[motorId] || linearMotorCooldowns[motorId]) {
      return;
    }

    setLinearMotorPendingCommand(motorId, command);
    setLinearMotorMessage(null);
    linearMotorCommand.mutate(
      { id: motorId, command },
      {
        onSuccess: () => {
          setLinearMotorActive(motorId, true);
          startLinearMotorCooldown(motorId);
          scheduleLinearMotorAutoStop(motorId);
          setLinearMotorMessage("Motorbefehl wurde gesendet.");
        },
        onError: (error) => {
          setLinearMotorMessage(
            isApiClientError(error) && error.status === 429
              ? formatLinearMotorRateLimitMessage(error.retryAfter)
              : error.message
          );
        },
        onSettled: () => {
          clearLinearMotorPendingCommand(motorId);
        },
      }
    );
  };

  const isEditing = editingSiteId !== null;
  const isSubmitting = createSite.isPending || updateSite.isPending;
  const isLiveMeasurementDisabled =
    livePanelInstrumentation.isPending || liveMeasurementCooldown;
  const selectedPanel =
    siteQuery.data?.solarPanels.find((panel) => panel.id === selectedPanelId) ?? null;

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader title="Installationsorte" description="Konfiguration der Installationsorte">
        <div className="relative">
          <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-muted-foreground" />
          <Input
            className="w-72 pl-8"
            placeholder="Nach Name suchen..."
            value={search}
            onChange={(event) => {
              setSearch(event.target.value);
              setPage(1);
            }}
          />
        </div>
      </PageHeader>

      <div className="space-y-6">
        <div className="space-y-4">
          <Card>
            <CardHeader />
            <CardContent className="space-y-4">
              {installationSitesQuery.isLoading ? (
                <LoadingSpinner />
              ) : installationSitesQuery.isError ? (
                <ErrorState
                  message={installationSitesQuery.error.message}
                  onRetry={() => {
                    void installationSitesQuery.refetch();
                  }}
                />
              ) : installationSitesQuery.data && installationSitesQuery.data.length > 0 ? (
                <>
                  <div className="overflow-hidden rounded-md border">
                    <table className="w-full text-sm">
                      <thead>
                        <tr className="border-b bg-muted/50">
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Name
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Koordinaten
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Panels
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Pairing Active
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Pairing Configured
                          </th>
                          <th className="px-4 py-3 text-right font-medium text-muted-foreground">
                            Aktionen
                          </th>
                        </tr>
                      </thead>
                      <tbody>
                        {installationSitesQuery.data.map((site) => (
                          <tr
                            key={site.id}
                            className={`border-b last:border-0 cursor-pointer transition-colors ${
                              selectedSiteId === site.id ? "bg-muted" : "hover:bg-muted/40"
                            }`}
                            onClick={() => {
                              handleSelectSite(site.id);
                            }}
                          >
                            <td className="px-4 py-3">
                              <div>
                                <p className="font-medium">{site.name}</p>
                                <p className="text-xs text-muted-foreground">ID {site.id}</p>
                              </div>
                            </td>
                            <td className="px-4 py-3 text-muted-foreground">
                              {site.latitude}, {site.longitude}
                            </td>
                            <td className="px-4 py-3 text-muted-foreground">
                              {site.solarPanels.length}
                            </td>
                            <td className="px-4 py-3">
                              {activePairingSiteIds.has(site.id) ? (
                                <Badge variant="success">Aktiv</Badge>
                              ) : (
                                <Badge variant="outline">Keine</Badge>
                              )}
                            </td>
                            <td className="px-4 py-3">
                              {hasConfiguredPairing(site) ? (
                                <Badge variant="success">Konfiguriert</Badge>
                              ) : (
                                <Badge variant="outline">Nicht konfiguriert</Badge>
                              )}
                            </td>
                            <td className="px-4 py-3 text-right">
                              <div className="flex justify-end gap-2">
                                <Button
                                  type="button"
                                  variant="outline"
                                  size="sm"
                                  disabled={updateSite.isPending}
                                  onClick={(event) => {
                                    event.stopPropagation();
                                    handleStartEdit(site);
                                  }}
                                >
                                  Bearbeiten
                                </Button>
                                <Button
                                  type="button"
                                  variant="destructive"
                                  size="sm"
                                  disabled={deleteSite.isPending}
                                  onClick={(event) => {
                                    event.stopPropagation();
                                    handleDelete(site.id, site.name);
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
                        disabled={installationSitesQuery.data.length < pageSize}
                        onClick={() => setPage((current) => current + 1)}
                      >
                        Weiter
                      </Button>
                    </div>
                  </div>
                </>
              ) : (
                <EmptyState message="Keine Installationsorte gefunden." />
              )}
              <div className="flex justify-end">
                <Button type="button" onClick={handleOpenCreate}>
                  <Plus className="mr-2 h-4 w-4" />
                  Neuen Installationsort anlegen
                </Button>
              </div>
            </CardContent>
          </Card>
        </div>

        {selectedSiteId !== null && (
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
                  <div className="grid gap-4 md:grid-cols-3">
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Name</p>
                      <p className="mt-1 font-semibold">{siteQuery.data.name}</p>
                    </div>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Breitengrad</p>
                      <p className="mt-1 font-semibold">{siteQuery.data.latitude}</p>
                    </div>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Längengrad</p>
                      <p className="mt-1 font-semibold">{siteQuery.data.longitude}</p>
                    </div>
                  </div>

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
                            </tr>
                          </thead>
                          <tbody>
                            {siteQuery.data.solarPanels.map((panel) => (
                              <tr
                                key={panel.id}
                                className={`border-b last:border-0 cursor-pointer transition-colors ${
                                  selectedPanelId === panel.id ? "bg-muted" : "hover:bg-muted/40"
                                }`}
                                onClick={() => handleSelectPanel(panel.id)}
                              >
                                <td className="px-4 py-3 font-medium">#{panel.id}</td>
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
                                disabled={isLiveMeasurementDisabled}
                                onClick={handleReadPanelInstrumentation}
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
                              <p className="text-sm text-muted-foreground">
                                GPIO Pin {selectedPanel.tiltMeasuringUnit.gpioPin}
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
                                disabled={isLiveMeasurementDisabled}
                                onClick={handleReadPanelInstrumentation}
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
                              <p className="text-sm text-muted-foreground">
                                GPIO Pin {selectedPanel.currentMeasuringUnit.gpioPin}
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
                        <div>
                          <h3 className="font-semibold">Linearmotoren</h3>
                          <p className="text-sm text-muted-foreground">
                            {selectedPanel.linearMotors.length} zugewiesene Motoren
                          </p>
                        </div>
                        {linearMotorMessage && (
                          <p className="text-sm text-muted-foreground">{linearMotorMessage}</p>
                        )}
                        {selectedPanel.linearMotors.length > 0 ? (
                          <div className="overflow-hidden rounded-md border">
                            <table className="w-full text-sm">
                              <thead>
                                <tr className="border-b bg-muted/50">
                                  <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                                    Name
                                  </th>
                                  <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                                    Motor-ID
                                  </th>
                                  <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                                    Move Up GPIO
                                  </th>
                                  <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                                    Move Down GPIO
                                  </th>
                                  <th className="px-4 py-3 text-right font-medium text-muted-foreground">
                                    Aktionen
                                  </th>
                                </tr>
                              </thead>
                              <tbody>
                                {selectedPanel.linearMotors.map((motor) => {
                                  const pendingCommand = linearMotorPendingCommands[motor.id];
                                  const moveDisabled =
                                    Boolean(pendingCommand) ||
                                    Boolean(linearMotorCooldowns[motor.id]);
                                  const stopDisabled =
                                    pendingCommand === "stop" || !activeLinearMotors[motor.id];

                                  return (
                                    <tr key={motor.id} className="border-b last:border-0">
                                      <td className="px-4 py-3 font-medium">
                                        {motor.name || "nicht gesetzt"}
                                      </td>
                                      <td className="px-4 py-3 text-muted-foreground">
                                        {motor.id}
                                      </td>
                                      <td className="px-4 py-3 text-muted-foreground">
                                        {motor.moveUpGpioPin}
                                      </td>
                                      <td className="px-4 py-3 text-muted-foreground">
                                        {motor.moveDownGpioPin}
                                      </td>
                                      <td className="px-4 py-3 text-right">
                                        <div className="flex justify-end gap-2">
                                          <Button
                                            type="button"
                                            variant="outline"
                                            size="sm"
                                            disabled={moveDisabled}
                                            onClick={() => handleLinearMotorMove(motor.id, "move-up")}
                                          >
                                            {pendingCommand === "move-up" ? "Fährt..." : "Hoch"}
                                          </Button>
                                          <Button
                                            type="button"
                                            variant="outline"
                                            size="sm"
                                            disabled={moveDisabled}
                                            onClick={() =>
                                              handleLinearMotorMove(motor.id, "move-down")
                                            }
                                          >
                                            {pendingCommand === "move-down" ? "Fährt..." : "Runter"}
                                          </Button>
                                          <Button
                                            type="button"
                                            variant="secondary"
                                            size="sm"
                                            disabled={stopDisabled}
                                            onClick={() => handleLinearMotorStop(motor.id, false)}
                                          >
                                            {pendingCommand === "stop" ? "Stoppt..." : "Stop"}
                                          </Button>
                                        </div>
                                        {activeLinearMotors[motor.id] && (
                                          <p className="mt-1 text-xs text-muted-foreground">
                                            Motor aktiv, automatischer Stop nach kurzer Laufzeit.
                                          </p>
                                        )}
                                      </td>
                                    </tr>
                                  );
                                })}
                              </tbody>
                            </table>
                          </div>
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
        )}
      </div>

      <Dialog open={siteFormDialogOpen} onOpenChange={handleSiteFormDialogOpenChange}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>
              {isEditing ? "Installationsort bearbeiten" : "Neuen Installationsort anlegen"}
            </DialogTitle>
            <DialogDescription>
              {isEditing
                ? "Bearbeite Name, Breiten- und Längengrad des ausgewählten Installationsorts."
                : "Lege einen neuen Installationsort an."}
            </DialogDescription>
          </DialogHeader>
          <form onSubmit={createForm.handleSubmit(handleSubmit)} className="space-y-4">
            <div className="space-y-2">
              <Label htmlFor="site-name">Name</Label>
              <Input id="site-name" {...createForm.register("name")} placeholder="Dach Südseite" />
              {createForm.formState.errors.name && (
                <p className="text-xs text-destructive">
                  {createForm.formState.errors.name.message}
                </p>
              )}
            </div>

            <div className="space-y-2">
              <Label htmlFor="site-latitude">Breitengrad</Label>
              <Input
                id="site-latitude"
                type="number"
                step="0.000001"
                {...createForm.register("latitude")}
              />
              {createForm.formState.errors.latitude && (
                <p className="text-xs text-destructive">
                  {createForm.formState.errors.latitude.message}
                </p>
              )}
            </div>

            <div className="space-y-2">
              <Label htmlFor="site-longitude">Längengrad</Label>
              <Input
                id="site-longitude"
                type="number"
                step="0.000001"
                {...createForm.register("longitude")}
              />
              {createForm.formState.errors.longitude && (
                <p className="text-xs text-destructive">
                  {createForm.formState.errors.longitude.message}
                </p>
              )}
            </div>

            <DialogFooter className="gap-2 sm:gap-0">
              {isEditing && (
                <Button
                  type="button"
                  variant="outline"
                  onClick={handleCancelEdit}
                  disabled={updateSite.isPending}
                >
                  Abbrechen
                </Button>
              )}
              <Button type="submit" disabled={isSubmitting}>
                {isEditing
                  ? updateSite.isPending
                    ? "Wird gespeichert..."
                    : "Änderungen speichern"
                  : createSite.isPending
                    ? "Wird angelegt..."
                    : "Installationsort anlegen"}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  );
}
