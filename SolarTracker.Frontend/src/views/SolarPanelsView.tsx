"use client";

import { useEffect, useMemo, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useForm, type UseFormReturn } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Search } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/States";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import {
  useCreateCurrentMeasuringUnit,
  useCreateLinearMotor,
  useCreateSolarPanel,
  useCreateTiltMeasuringUnit,
  useDeleteCurrentMeasuringUnit,
  useDeleteLinearMotor,
  useDeleteSolarPanel,
  useDeleteTiltMeasuringUnit,
  useSolarPanel,
  useSolarPanels,
  useSolarTrackingConfiguration,
  useUpdateCurrentMeasuringUnit,
  useUpdateLinearMotor,
  useUpdateSolarPanel,
  useUpdateTiltMeasuringUnit,
  useUpdateSolarTrackingConfiguration,
} from "@/features/detection/hooks";
import {
  useInstallationSite,
  useInstallationSites,
  useInstallationSitesByIds,
} from "@/features/files/hooks";
import {
  createLinearMotorFormSchema,
  createSolarPanelFormSchema,
  panelUnitFormSchema,
  trackingConfigurationFormSchema,
  type CreateLinearMotorFormValues,
  type CreateSolarPanelFormValues,
  type PanelUnitFormValues,
  type SolarPanel,
  type TrackingConfigurationFormValues,
} from "@/lib/schemas";
import {
  collectGpioPinAssignments,
  findGpioPinConflict,
  formatGpioPinConflictMessage,
  type GpioPinAssignment,
  type GpioPinOwnerExclusion,
} from "@/lib/gpioPinAvailability";

function reportSinglePinConflict(
  form: UseFormReturn<PanelUnitFormValues>,
  pin: number,
  assignments: readonly GpioPinAssignment[],
  exclusion: GpioPinOwnerExclusion | undefined
): boolean {
  const conflict = findGpioPinConflict(pin, assignments, exclusion);
  if (!conflict) {
    return false;
  }
  form.setError("gpioPin", { type: "manual", message: formatGpioPinConflictMessage(conflict) });
  return true;
}

function reportLinearMotorPinConflicts(
  form: UseFormReturn<CreateLinearMotorFormValues>,
  values: CreateLinearMotorFormValues,
  assignments: readonly GpioPinAssignment[],
  exclusion: GpioPinOwnerExclusion | undefined
): boolean {
  const moveUpConflict = findGpioPinConflict(values.moveUpGpioPin, assignments, exclusion);
  const moveDownConflict = findGpioPinConflict(values.moveDownGpioPin, assignments, exclusion);

  let blocked = false;
  if (moveUpConflict) {
    form.setError("moveUpGpioPin", {
      type: "manual",
      message: formatGpioPinConflictMessage(moveUpConflict),
    });
    blocked = true;
  }
  if (moveDownConflict) {
    form.setError("moveDownGpioPin", {
      type: "manual",
      message: formatGpioPinConflictMessage(moveDownConflict),
    });
    blocked = true;
  }
  return blocked;
}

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
  const [isEditingTiltMeasuringUnit, setIsEditingTiltMeasuringUnit] = useState(false);
  const [isEditingCurrentMeasuringUnit, setIsEditingCurrentMeasuringUnit] = useState(false);
  const [editingLinearMotorId, setEditingLinearMotorId] = useState<number | null>(null);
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
  const selectedPanelInstallationSiteId = panelQuery.data?.installationSiteId ?? null;
  const selectedInstallationSiteQuery = useInstallationSite(selectedPanelInstallationSiteId);
  const trackingConfigurationQuery = useSolarTrackingConfiguration(selectedPanelId);
  const createTiltMeasuringUnit = useCreateTiltMeasuringUnit(selectedPanelId);
  const updateTiltMeasuringUnit = useUpdateTiltMeasuringUnit(selectedPanelId);
  const deleteTiltMeasuringUnit = useDeleteTiltMeasuringUnit(selectedPanelId);
  const createCurrentMeasuringUnit = useCreateCurrentMeasuringUnit(selectedPanelId);
  const updateCurrentMeasuringUnit = useUpdateCurrentMeasuringUnit(selectedPanelId);
  const deleteCurrentMeasuringUnit = useDeleteCurrentMeasuringUnit(selectedPanelId);
  const createLinearMotor = useCreateLinearMotor(selectedPanelId);
  const updateLinearMotor = useUpdateLinearMotor(selectedPanelId);
  const deleteLinearMotor = useDeleteLinearMotor(selectedPanelId);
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

  const tiltMeasuringUnitForm = useForm<PanelUnitFormValues>({
    resolver: zodResolver(panelUnitFormSchema),
    defaultValues: {
      name: "",
      gpioPin: 0,
    },
  });

  const currentMeasuringUnitForm = useForm<PanelUnitFormValues>({
    resolver: zodResolver(panelUnitFormSchema),
    defaultValues: {
      name: "",
      gpioPin: 0,
    },
  });

  const linearMotorForm = useForm<CreateLinearMotorFormValues>({
    resolver: zodResolver(createLinearMotorFormSchema),
    defaultValues: {
      name: "",
      moveUpGpioPin: 0,
      moveDownGpioPin: 1,
    },
  });

  const editLinearMotorForm = useForm<CreateLinearMotorFormValues>({
    resolver: zodResolver(createLinearMotorFormSchema),
    defaultValues: {
      name: "",
      moveUpGpioPin: 0,
      moveDownGpioPin: 1,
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

  const siteGpioPinAssignments: GpioPinAssignment[] = useMemo(
    () => collectGpioPinAssignments(selectedInstallationSiteQuery.data ?? null),
    [selectedInstallationSiteQuery.data]
  );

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

  /* eslint-disable react-hooks/set-state-in-effect */
  useEffect(() => {
    setEditingLinearMotorId(null);
    setIsEditingTiltMeasuringUnit(false);
    setIsEditingCurrentMeasuringUnit(false);
    editLinearMotorForm.reset({
      name: "",
      moveUpGpioPin: 0,
      moveDownGpioPin: 1,
    });
    tiltMeasuringUnitForm.reset({
      name: "",
      gpioPin: 0,
    });
    currentMeasuringUnitForm.reset({
      name: "",
      gpioPin: 0,
    });
  }, [selectedPanelId, currentMeasuringUnitForm, editLinearMotorForm, tiltMeasuringUnitForm]);
  /* eslint-enable react-hooks/set-state-in-effect */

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

  const handleCreateLinearMotor = (values: CreateLinearMotorFormValues) => {
    if (reportLinearMotorPinConflicts(linearMotorForm, values, siteGpioPinAssignments, undefined)) {
      return;
    }

    createLinearMotor.mutate(values, {
      onSuccess: () => {
        linearMotorForm.reset({
          name: "",
          moveUpGpioPin: 0,
          moveDownGpioPin: 1,
        });
      },
    });
  };

  const handleSubmitTiltMeasuringUnit = (values: PanelUnitFormValues) => {
    const existing = panelQuery.data?.tiltMeasuringUnit;
    const exclusion: GpioPinOwnerExclusion | undefined = existing
      ? { ownerKind: "TiltMeasuringUnit", ownerEntityId: existing.id }
      : undefined;

    if (
      reportSinglePinConflict(
        tiltMeasuringUnitForm,
        values.gpioPin,
        siteGpioPinAssignments,
        exclusion
      )
    ) {
      return;
    }

    if (existing) {
      updateTiltMeasuringUnit.mutate(
        { id: existing.id, payload: values },
        {
          onSuccess: () => {
            setIsEditingTiltMeasuringUnit(false);
          },
        }
      );
      return;
    }

    createTiltMeasuringUnit.mutate(values, {
      onSuccess: () => {
        tiltMeasuringUnitForm.reset({
          name: "",
          gpioPin: 0,
        });
      },
    });
  };

  const handleDeleteTiltUnit = (id: number) => {
    if (!window.confirm("Neigungssensor wirklich löschen?")) {
      return;
    }

    deleteTiltMeasuringUnit.mutate(id, {
      onSuccess: () => {
        setIsEditingTiltMeasuringUnit(false);
        tiltMeasuringUnitForm.reset({
          name: "",
          gpioPin: 0,
        });
      },
    });
  };

  const handleStartEditTiltMeasuringUnit = () => {
    if (!panelQuery.data?.tiltMeasuringUnit) {
      return;
    }

    tiltMeasuringUnitForm.reset({
      name: panelQuery.data.tiltMeasuringUnit.name || "",
      gpioPin: panelQuery.data.tiltMeasuringUnit.gpioPin,
    });
    setIsEditingTiltMeasuringUnit(true);
  };

  const handleSubmitCurrentMeasuringUnit = (values: PanelUnitFormValues) => {
    const existing = panelQuery.data?.currentMeasuringUnit;
    const exclusion: GpioPinOwnerExclusion | undefined = existing
      ? { ownerKind: "CurrentMeasuringUnit", ownerEntityId: existing.id }
      : undefined;

    if (
      reportSinglePinConflict(
        currentMeasuringUnitForm,
        values.gpioPin,
        siteGpioPinAssignments,
        exclusion
      )
    ) {
      return;
    }

    if (existing) {
      updateCurrentMeasuringUnit.mutate(
        { id: existing.id, payload: values },
        {
          onSuccess: () => {
            setIsEditingCurrentMeasuringUnit(false);
          },
        }
      );
      return;
    }

    createCurrentMeasuringUnit.mutate(values, {
      onSuccess: () => {
        currentMeasuringUnitForm.reset({
          name: "",
          gpioPin: 0,
        });
      },
    });
  };

  const handleDeleteCurrentUnit = (id: number) => {
    if (!window.confirm("Stromsensor wirklich löschen?")) {
      return;
    }

    deleteCurrentMeasuringUnit.mutate(id, {
      onSuccess: () => {
        setIsEditingCurrentMeasuringUnit(false);
        currentMeasuringUnitForm.reset({
          name: "",
          gpioPin: 0,
        });
      },
    });
  };

  const handleStartEditCurrentMeasuringUnit = () => {
    if (!panelQuery.data?.currentMeasuringUnit) {
      return;
    }

    currentMeasuringUnitForm.reset({
      name: panelQuery.data.currentMeasuringUnit.name || "",
      gpioPin: panelQuery.data.currentMeasuringUnit.gpioPin,
    });
    setIsEditingCurrentMeasuringUnit(true);
  };

  const handleStartEditLinearMotor = (motor: {
    id: number;
    name: string | null;
    moveUpGpioPin: number;
    moveDownGpioPin: number;
  }) => {
    setEditingLinearMotorId(motor.id);
    editLinearMotorForm.reset({
      name: motor.name || "",
      moveUpGpioPin: motor.moveUpGpioPin,
      moveDownGpioPin: motor.moveDownGpioPin,
    });
  };

  const handleUpdateLinearMotor = (values: CreateLinearMotorFormValues) => {
    if (editingLinearMotorId === null) {
      return;
    }

    const exclusion: GpioPinOwnerExclusion = {
      ownerKind: "LinearMotor",
      ownerEntityId: editingLinearMotorId,
    };

    if (
      reportLinearMotorPinConflicts(editLinearMotorForm, values, siteGpioPinAssignments, exclusion)
    ) {
      return;
    }

    updateLinearMotor.mutate(
      { id: editingLinearMotorId, payload: values },
      {
        onSuccess: () => {
          setEditingLinearMotorId(null);
          editLinearMotorForm.reset({
            name: "",
            moveUpGpioPin: 0,
            moveDownGpioPin: 1,
          });
        },
      }
    );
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

  const handleDeleteLinearMotor = (id: number) => {
    if (!window.confirm("Linearmotor wirklich löschen?")) {
      return;
    }

    deleteLinearMotor.mutate(id, {
      onSuccess: () => {
        if (editingLinearMotorId === id) {
          setEditingLinearMotorId(null);
          editLinearMotorForm.reset({
            name: "",
            moveUpGpioPin: 0,
            moveDownGpioPin: 1,
          });
        }
      },
    });
  };

  const getInstallationSiteLabel = (installationSiteId: number) => {
    return installationSiteNameById.get(installationSiteId) ?? "Standort wird geladen...";
  };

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
                  disabled={installationSitesQuery.isLoading || installationSitesQuery.isError}
                >
                  {installationSitesQuery.isLoading && (
                    <option value="">Installationsorte werden geladen...</option>
                  )}
                  {!installationSitesQuery.isLoading &&
                    installationSitesQuery.data?.length === 0 && (
                      <option value="">Keine Installationsorte verfügbar</option>
                    )}
                  {installationSitesQuery.data?.map((site) => (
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
                {installationSitesQuery.data && installationSitesQuery.data.length > 0 && (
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
                    installationSitesQuery.isLoading ||
                    installationSitesQuery.isError ||
                    !installationSitesQuery.data?.length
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
                    {panelQuery.data.tiltMeasuringUnit?.name ||
                      panelQuery.data.tiltMeasuringUnit?.id ||
                      "nicht vorhanden"}
                  </p>
                </div>
                <div className="rounded-md border p-4">
                  <p className="text-sm text-muted-foreground">Stromsensor</p>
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
            <CardTitle>Neigungssensor</CardTitle>
            <CardDescription>Verwalte den Neigungssensor des ausgewählten Panels.</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            {selectedPanelId === null ? (
              <EmptyState message="Bitte zuerst ein Solarpanel auswählen." />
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
                {panelQuery.data.tiltMeasuringUnit && !isEditingTiltMeasuringUnit ? (
                  <>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Name</p>
                      <p className="mt-1 font-semibold">
                        {panelQuery.data.tiltMeasuringUnit.name || "nicht gesetzt"}
                      </p>
                    </div>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">GPIO Pin</p>
                      <p className="mt-1 font-semibold">
                        {panelQuery.data.tiltMeasuringUnit.gpioPin}
                      </p>
                    </div>
                    <div className="flex gap-2">
                      <Button
                        type="button"
                        variant="outline"
                        onClick={handleStartEditTiltMeasuringUnit}
                      >
                        Bearbeiten
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        disabled={deleteTiltMeasuringUnit.isPending}
                        onClick={() => handleDeleteTiltUnit(panelQuery.data.tiltMeasuringUnit!.id)}
                      >
                        Löschen
                      </Button>
                    </div>
                  </>
                ) : (
                  <form
                    onSubmit={tiltMeasuringUnitForm.handleSubmit(handleSubmitTiltMeasuringUnit)}
                    className="space-y-4"
                  >
                    <div className="space-y-2">
                      <Label htmlFor="tilt-unit-name">Name</Label>
                      <Input
                        id="tilt-unit-name"
                        {...tiltMeasuringUnitForm.register("name")}
                        placeholder="Neigungssensor"
                      />
                    </div>
                    <div className="space-y-2">
                      <Label htmlFor="tilt-unit-gpio">GPIO Pin</Label>
                      <Input
                        id="tilt-unit-gpio"
                        type="number"
                        min="0"
                        max="27"
                        {...tiltMeasuringUnitForm.register("gpioPin")}
                      />
                      {tiltMeasuringUnitForm.formState.errors.gpioPin && (
                        <p className="text-xs text-destructive">
                          {tiltMeasuringUnitForm.formState.errors.gpioPin.message}
                        </p>
                      )}
                    </div>
                    <div className="flex gap-2">
                      <Button
                        type="submit"
                        className="flex-1"
                        disabled={
                          createTiltMeasuringUnit.isPending || updateTiltMeasuringUnit.isPending
                        }
                      >
                        {panelQuery.data.tiltMeasuringUnit
                          ? updateTiltMeasuringUnit.isPending
                            ? "Wird gespeichert..."
                            : "Änderungen speichern"
                          : createTiltMeasuringUnit.isPending
                            ? "Wird angelegt..."
                            : "Neigungssensor anlegen"}
                      </Button>
                      {panelQuery.data.tiltMeasuringUnit && (
                        <Button
                          type="button"
                          variant="outline"
                          onClick={() => setIsEditingTiltMeasuringUnit(false)}
                        >
                          Abbrechen
                        </Button>
                      )}
                    </div>
                  </form>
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
                {panelQuery.data.currentMeasuringUnit && !isEditingCurrentMeasuringUnit ? (
                  <>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">Name</p>
                      <p className="mt-1 font-semibold">
                        {panelQuery.data.currentMeasuringUnit.name || "nicht gesetzt"}
                      </p>
                    </div>
                    <div className="rounded-md border p-4">
                      <p className="text-sm text-muted-foreground">GPIO Pin</p>
                      <p className="mt-1 font-semibold">
                        {panelQuery.data.currentMeasuringUnit.gpioPin}
                      </p>
                    </div>
                    <div className="flex gap-2">
                      <Button
                        type="button"
                        variant="outline"
                        onClick={handleStartEditCurrentMeasuringUnit}
                      >
                        Bearbeiten
                      </Button>
                      <Button
                        type="button"
                        variant="destructive"
                        disabled={deleteCurrentMeasuringUnit.isPending}
                        onClick={() =>
                          handleDeleteCurrentUnit(panelQuery.data.currentMeasuringUnit!.id)
                        }
                      >
                        Löschen
                      </Button>
                    </div>
                  </>
                ) : (
                  <form
                    onSubmit={currentMeasuringUnitForm.handleSubmit(
                      handleSubmitCurrentMeasuringUnit
                    )}
                    className="space-y-4"
                  >
                    <div className="space-y-2">
                      <Label htmlFor="current-unit-name">Name</Label>
                      <Input
                        id="current-unit-name"
                        {...currentMeasuringUnitForm.register("name")}
                        placeholder="Stromsensor"
                      />
                    </div>
                    <div className="space-y-2">
                      <Label htmlFor="current-unit-gpio">GPIO Pin</Label>
                      <Input
                        id="current-unit-gpio"
                        type="number"
                        min="0"
                        max="27"
                        {...currentMeasuringUnitForm.register("gpioPin")}
                      />
                      {currentMeasuringUnitForm.formState.errors.gpioPin && (
                        <p className="text-xs text-destructive">
                          {currentMeasuringUnitForm.formState.errors.gpioPin.message}
                        </p>
                      )}
                    </div>
                    <div className="flex gap-2">
                      <Button
                        type="submit"
                        className="flex-1"
                        disabled={
                          createCurrentMeasuringUnit.isPending ||
                          updateCurrentMeasuringUnit.isPending
                        }
                      >
                        {panelQuery.data.currentMeasuringUnit
                          ? updateCurrentMeasuringUnit.isPending
                            ? "Wird gespeichert..."
                            : "Änderungen speichern"
                          : createCurrentMeasuringUnit.isPending
                            ? "Wird angelegt..."
                            : "Stromsensor anlegen"}
                      </Button>
                      {panelQuery.data.currentMeasuringUnit && (
                        <Button
                          type="button"
                          variant="outline"
                          onClick={() => setIsEditingCurrentMeasuringUnit(false)}
                        >
                          Abbrechen
                        </Button>
                      )}
                    </div>
                  </form>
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
              {panelQuery.data.linearMotors.length > 0 ? (
                <div className="space-y-3">
                  {panelQuery.data.linearMotors.map((motor) => (
                    <div key={motor.id} className="grid gap-3 rounded-md border p-4 md:grid-cols-4">
                      <div>
                        <p className="text-sm text-muted-foreground">Name</p>
                        <p className="mt-1 font-semibold">{motor.name || "nicht gesetzt"}</p>
                      </div>
                      <div>
                        <p className="text-sm text-muted-foreground">Motor-ID</p>
                        <p className="mt-1 font-semibold">{motor.id}</p>
                      </div>
                      <div>
                        <p className="text-sm text-muted-foreground">Move Up GPIO</p>
                        <p className="mt-1 font-semibold">{motor.moveUpGpioPin}</p>
                      </div>
                      <div>
                        <p className="text-sm text-muted-foreground">Move Down GPIO</p>
                        <p className="mt-1 font-semibold">{motor.moveDownGpioPin}</p>
                      </div>
                      <div className="md:col-span-4 flex gap-2">
                        <Button
                          type="button"
                          variant="outline"
                          size="sm"
                          onClick={() => handleStartEditLinearMotor(motor)}
                        >
                          Bearbeiten
                        </Button>
                        <Button
                          type="button"
                          variant="destructive"
                          size="sm"
                          disabled={deleteLinearMotor.isPending}
                          onClick={() => handleDeleteLinearMotor(motor.id)}
                        >
                          Löschen
                        </Button>
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <EmptyState message="Diesem Solarpanel sind noch keine Linearmotoren zugewiesen." />
              )}

              {editingLinearMotorId !== null && (
                <form
                  onSubmit={editLinearMotorForm.handleSubmit(handleUpdateLinearMotor)}
                  className="grid gap-4 rounded-md border p-4 md:grid-cols-2"
                >
                  <div className="space-y-2 md:col-span-2">
                    <Label htmlFor="edit-linear-motor-name">Linearmotor bearbeiten</Label>
                    <Input
                      id="edit-linear-motor-name"
                      {...editLinearMotorForm.register("name")}
                      placeholder="Motor links"
                    />
                  </div>

                  <div className="space-y-2">
                    <Label htmlFor="edit-move-up-gpio">Move Up GPIO Pin</Label>
                    <Input
                      id="edit-move-up-gpio"
                      type="number"
                      min="0"
                      max="27"
                      {...editLinearMotorForm.register("moveUpGpioPin")}
                    />
                    {editLinearMotorForm.formState.errors.moveUpGpioPin && (
                      <p className="text-xs text-destructive">
                        {editLinearMotorForm.formState.errors.moveUpGpioPin.message}
                      </p>
                    )}
                  </div>

                  <div className="space-y-2">
                    <Label htmlFor="edit-move-down-gpio">Move Down GPIO Pin</Label>
                    <Input
                      id="edit-move-down-gpio"
                      type="number"
                      min="0"
                      max="27"
                      {...editLinearMotorForm.register("moveDownGpioPin")}
                    />
                    {editLinearMotorForm.formState.errors.moveDownGpioPin && (
                      <p className="text-xs text-destructive">
                        {editLinearMotorForm.formState.errors.moveDownGpioPin.message}
                      </p>
                    )}
                  </div>

                  <div className="md:col-span-2 flex gap-2">
                    <Button type="submit" className="flex-1" disabled={updateLinearMotor.isPending}>
                      {updateLinearMotor.isPending
                        ? "Linearmotor wird gespeichert..."
                        : "Änderungen speichern"}
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      onClick={() => setEditingLinearMotorId(null)}
                    >
                      Abbrechen
                    </Button>
                  </div>
                </form>
              )}

              <form
                onSubmit={linearMotorForm.handleSubmit(handleCreateLinearMotor)}
                className="grid gap-4 rounded-md border p-4 md:grid-cols-2"
              >
                <div className="space-y-2 md:col-span-2">
                  <Label htmlFor="linear-motor-name">Name</Label>
                  <Input
                    id="linear-motor-name"
                    {...linearMotorForm.register("name")}
                    placeholder="Motor links"
                  />
                </div>

                <div className="space-y-2">
                  <Label htmlFor="move-up-gpio">Move Up GPIO Pin</Label>
                  <Input
                    id="move-up-gpio"
                    type="number"
                    min="0"
                    max="27"
                    {...linearMotorForm.register("moveUpGpioPin")}
                  />
                  {linearMotorForm.formState.errors.moveUpGpioPin && (
                    <p className="text-xs text-destructive">
                      {linearMotorForm.formState.errors.moveUpGpioPin.message}
                    </p>
                  )}
                </div>

                <div className="space-y-2">
                  <Label htmlFor="move-down-gpio">Move Down GPIO Pin</Label>
                  <Input
                    id="move-down-gpio"
                    type="number"
                    min="0"
                    max="27"
                    {...linearMotorForm.register("moveDownGpioPin")}
                  />
                  {linearMotorForm.formState.errors.moveDownGpioPin && (
                    <p className="text-xs text-destructive">
                      {linearMotorForm.formState.errors.moveDownGpioPin.message}
                    </p>
                  )}
                </div>

                {linearMotorForm.formState.errors.name && (
                  <p className="text-xs text-destructive md:col-span-2">
                    {linearMotorForm.formState.errors.name.message}
                  </p>
                )}

                <div className="md:col-span-2">
                  <Button type="submit" className="w-full" disabled={createLinearMotor.isPending}>
                    {createLinearMotor.isPending
                      ? "Linearmotor wird zugewiesen..."
                      : "Linearmotor zuweisen"}
                  </Button>
                </div>
              </form>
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
