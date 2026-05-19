"use client";

import { useEffect, useMemo, useState } from "react";
import { useSearchParams } from "next/navigation";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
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
import { parsePositiveIntegerParam } from "@/features/solar-panels/functions/parse-positive-integer-param";
import {
  createSolarPanelFormSchema,
  trackingConfigurationFormSchema,
  type CreateSolarPanelFormValues,
  type SolarPanel,
  type TrackingConfigurationFormValues,
} from "@/lib/schemas";

const pageSize = 10;

export function useSolarPanelsView() {
  const searchParams = useSearchParams();
  const initialPanelId = parsePositiveIntegerParam(searchParams.get("panelId"));
  const initialInstallationSiteId = parsePositiveIntegerParam(
    searchParams.get("installationSiteId"),
  );

  const [selectedPanelId, setSelectedPanelId] = useState<number | null>(initialPanelId);
  const [editingPanelId, setEditingPanelId] = useState<number | null>(null);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);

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

  const onSubmitSolarPanel = (values: CreateSolarPanelFormValues) => {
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

  const onStartEditSolarPanel = (panel: SolarPanel) => {
    setEditingPanelId(panel.id);
    createForm.reset({
      installationSiteId: panel.installationSiteId,
      serialNumber: panel.serialNumber ?? "",
    });
  };

  const onCancelEditSolarPanel = () => {
    setEditingPanelId(null);
    resetCreateForm();
  };

  const onTrackingConfigurationSubmit = (values: TrackingConfigurationFormValues) => {
    updateTrackingConfiguration.mutate(values);
  };

  const onDeleteSolarPanel = (id: number, label: string) => {
    if (!window.confirm(`Solarpanel ${label} wirklich löschen?`)) {
      return;
    }

    deleteSolarPanel.mutate(id, {
      onSuccess: () => {
        if (editingPanelId === id) {
          onCancelEditSolarPanel();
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
  return {
    search,
    setSearch,
    page,
    setPage,
    pageSize,
    installationSitesQuery,
    solarPanelsQuery,
    panelQuery,
    trackingConfigurationQuery,
    selectedPanelId,
    setSelectedPanelId,
    editingPanelId,
    createForm,
    trackingForm,
    installationSiteNameById,
    getInstallationSiteLabel,
    onSubmitSolarPanel,
    onStartEditSolarPanel,
    onCancelEditSolarPanel,
    onTrackingConfigurationSubmit,
    onDeleteSolarPanel,
    installationSitesPending,
    hasInstallationSites,
    installationSiteFormDisabled,
    solarPanelsPending,
    panelPending,
    trackingConfigurationPending,
    createSolarPanelPending: createSolarPanel.isPending,
    updateSolarPanelPending: updateSolarPanel.isPending,
    deleteSolarPanelPending: deleteSolarPanel.isPending,
    updateTrackingConfigurationPending: updateTrackingConfiguration.isPending,
  };
}
