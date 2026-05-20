"use client";

import { useEffect, useMemo, useRef, useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { isApiClientError } from "@/api/client";
import {
  useCreateInstallationSite,
  useDeleteInstallationSite,
  useInstallationSite,
  useInstallationSites,
  useRevokeConfiguredPairing,
  useUpdateInstallationSite,
} from "@/features/files/hooks";
import { hasConfiguredPairing } from "@/features/installation-sites/functions/has-configured-pairing";
import { hasInstallationSiteSolarPanels } from "@/features/installation-sites/functions/has-installation-site-solar-panels";
import { useLivePanelInstrumentation } from "@/features/instrumentation/hooks";
import { useLinearMotorCommand } from "@/features/linear-motors/hooks";
import { useSoCDevices } from "@/features/soc-devices/hooks";
import { formatLinearMotorRateLimitMessage } from "@/features/installation-sites/functions/format-linear-motor-rate-limit-message";
import { formatRateLimitMessage } from "@/features/installation-sites/functions/format-rate-limit-message";
import { formatRecordedAt } from "@/features/installation-sites/functions/format-recorded-at";
import {
  createInstallationSiteFormSchema,
  type CreateInstallationSiteFormValues,
  type InstallationSite,
  type LivePanelInstrumentation,
} from "@/lib/schemas";
import type { LinearMotorCommand } from "@/types/linear-motors/linear-motor-command";
import type { LinearMotorFlags } from "@/types/installation-sites/linear-motor-flags";
import type { LinearMotorPendingCommands } from "@/types/installation-sites/linear-motor-pending-commands";

const linearMotorCommandCooldownMs = 1_000;
const linearMotorAutoStopMs = 1_000;
const pageSize = 10;

export function useInstallationSitesView() {
  const [selectedSiteId, setSelectedSiteId] = useState<number | null>(null);
  const [selectedPanelId, setSelectedPanelId] = useState<number | null>(null);
  const [editingSiteId, setEditingSiteId] = useState<number | null>(null);
  const [siteFormDialogOpen, setSiteFormDialogOpen] = useState(false);
  const [revokePairingConfirmOpen, setRevokePairingConfirmOpen] = useState(false);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const [panelInstrumentationReading, setPanelInstrumentationReading] =
    useState<LivePanelInstrumentation | null>(null);
  const [panelInstrumentationMessage, setPanelInstrumentationMessage] = useState<string | null>(
    null,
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
  const revokeConfiguredPairing = useRevokeConfiguredPairing();
  const livePanelInstrumentation = useLivePanelInstrumentation();
  const linearMotorCommand = useLinearMotorCommand();

  const createForm = useForm<CreateInstallationSiteFormValues>({
    resolver: zodResolver(createInstallationSiteFormSchema),
    defaultValues: { name: "", latitude: 0, longitude: 0 },
  });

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

  const resetForm = () => {
    createForm.reset({ name: "", latitude: 0, longitude: 0 });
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
        },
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

  const isSubmitting = createSite.isPending || updateSite.isPending;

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
    setSelectedPanelId((current) => (current === id ? null : id));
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
          `Frischer Messwert vom ${formatRecordedAt(reading.timestampUtc)} geladen.`,
        );
      },
      onError: (error) => {
        setPanelInstrumentationReading(null);
        setPanelInstrumentationMessage(
          isApiClientError(error) && error.status === 429
            ? formatRateLimitMessage(error.retryAfter)
            : error.message,
        );
      },
    });
  };

  const clearLinearMotorPendingCommand = (panelId: number) => {
    setLinearMotorPendingCommands((current) => {
      const next = { ...current };
      delete next[panelId];
      return next;
    });
  };

  const setLinearMotorPendingCommand = (panelId: number, command: LinearMotorCommand) => {
    setLinearMotorPendingCommands((current) => ({
      ...current,
      [panelId]: command,
    }));
  };

  const setLinearMotorActive = (panelId: number, active: boolean) => {
    setActiveLinearMotors((current) => ({
      ...current,
      [panelId]: active,
    }));
  };

  const clearLinearMotorAutoStop = (panelId: number) => {
    const timeoutId = linearMotorAutoStopTimeouts.current[panelId];
    if (timeoutId !== undefined) {
      window.clearTimeout(timeoutId);
      delete linearMotorAutoStopTimeouts.current[panelId];
    }
  };

  const startLinearMotorCooldown = (panelId: number) => {
    const timeoutId = linearMotorCooldownTimeouts.current[panelId];
    if (timeoutId !== undefined) {
      window.clearTimeout(timeoutId);
    }

    setLinearMotorCooldowns((current) => ({
      ...current,
      [panelId]: true,
    }));
    linearMotorCooldownTimeouts.current[panelId] = window.setTimeout(() => {
      setLinearMotorCooldowns((current) => {
        const next = { ...current };
        delete next[panelId];
        return next;
      });
      delete linearMotorCooldownTimeouts.current[panelId];
    }, linearMotorCommandCooldownMs);
  };

  const handleLinearMotorStop = (panelId: number, automatic: boolean) => {
    if (linearMotorPendingCommands[panelId] === "stop") {
      return;
    }

    setLinearMotorPendingCommand(panelId, "stop");
    clearLinearMotorAutoStop(panelId);
    linearMotorCommand.mutate(
      { solarPanelId: panelId, command: "stop" },
      {
        onSuccess: () => {
          setLinearMotorActive(panelId, false);
          if (!automatic) {
            setLinearMotorMessage("Panelbewegung wurde gestoppt.");
          }
        },
        onError: (error) => {
          setLinearMotorMessage(error.message);
        },
        onSettled: () => {
          clearLinearMotorPendingCommand(panelId);
        },
      },
    );
  };

  const scheduleLinearMotorAutoStop = (panelId: number) => {
    clearLinearMotorAutoStop(panelId);
    linearMotorAutoStopTimeouts.current[panelId] = window.setTimeout(() => {
      delete linearMotorAutoStopTimeouts.current[panelId];
      handleLinearMotorStop(panelId, true);
    }, linearMotorAutoStopMs);
  };

  const handleLinearMotorMove = (panelId: number, command: Exclude<LinearMotorCommand, "stop">) => {
    if (linearMotorPendingCommands[panelId] || linearMotorCooldowns[panelId]) {
      return;
    }

    setLinearMotorPendingCommand(panelId, command);
    setLinearMotorMessage(null);
    linearMotorCommand.mutate(
      { solarPanelId: panelId, command },
      {
        onSuccess: () => {
          setLinearMotorActive(panelId, true);
          startLinearMotorCooldown(panelId);
          scheduleLinearMotorAutoStop(panelId);
          setLinearMotorMessage("Panelbefehl wurde gesendet.");
        },
        onError: (error) => {
          setLinearMotorMessage(
            isApiClientError(error) && error.status === 429
              ? formatLinearMotorRateLimitMessage(error.retryAfter)
              : error.message,
          );
        },
        onSettled: () => {
          clearLinearMotorPendingCommand(panelId);
        },
      },
    );
  };

  const isEditing = editingSiteId !== null;
  const isLiveMeasurementDisabled =
    livePanelInstrumentation.isPending || liveMeasurementCooldown;
  const selectedPanel =
    siteQuery.data?.solarPanels.find((panel) => panel.id === selectedPanelId) ?? null;
  const isSelectedSiteConnected =
    selectedSiteId !== null && activePairingSiteIds.has(selectedSiteId);
  const selectedSitePairingDeviceName = useMemo(() => {
    if (selectedSiteId === null) {
      return null;
    }

    const device = socDevicesQuery.data?.find(
      (entry) => entry.installationSiteId === selectedSiteId,
    );
    return device?.name ?? null;
  }, [selectedSiteId, socDevicesQuery.data]);
  const editingSite =
    installationSitesQuery.data?.find((site) => site.id === editingSiteId) ??
    (siteQuery.data?.id === editingSiteId ? siteQuery.data : null);
  const editingSiteHasSocDevice = useMemo(
    () =>
      editingSiteId !== null &&
      (socDevicesQuery.data?.some((device) => device.installationSiteId === editingSiteId) ?? false),
    [editingSiteId, socDevicesQuery.data],
  );
  const showRevokeConfiguredPairing =
    isEditing &&
    editingSite != null &&
    (hasConfiguredPairing(editingSite) || editingSiteHasSocDevice);
  const revokeConfiguredPairingDisabled =
    editingSite != null && !hasInstallationSiteSolarPanels(editingSite);

  const handleRevokeConfiguredPairing = () => {
    if (editingSiteId === null || revokeConfiguredPairingDisabled) {
      return;
    }

    setRevokePairingConfirmOpen(true);
  };

  const handleRevokePairingConfirmOpenChange = (open: boolean) => {
    if (!open && revokeConfiguredPairing.isPending) {
      return;
    }

    setRevokePairingConfirmOpen(open);
  };

  const handleConfirmRevokeConfiguredPairing = () => {
    if (editingSiteId === null) {
      return;
    }

    revokeConfiguredPairing.mutate(editingSiteId, {
      onSuccess: () => {
        setRevokePairingConfirmOpen(false);
        if (selectedSiteId === editingSiteId) {
          setSelectedPanelId(null);
          resetPanelInstrumentation();
        }
        setEditingSiteId(null);
        setSiteFormDialogOpen(false);
        resetForm();
      },
    });
  };

  const revokePairingSiteName =
    editingSite?.name ?? (editingSiteId !== null ? `ID ${editingSiteId}` : "");

  return {
    search,
    setSearch,
    setPage,
    page,
    pageSize,
    installationSitesQuery,
    activePairingSiteIds,
    isSelectedSiteConnected,
    selectedSitePairingDeviceName,
    selectedSiteId,
    siteQuery,
    selectedPanelId,
    selectedPanel,
    handleSelectSite,
    handleSelectPanel,
    handleStartEdit,
    handleDelete,
    handleOpenCreate,
    updateSite,
    deleteSite,
    panelInstrumentationReading,
    panelInstrumentationMessage,
    isLiveMeasurementDisabled,
    handleReadPanelInstrumentation,
    linearMotorMessage,
    linearMotorPendingCommands,
    linearMotorCooldowns,
    activeLinearMotors,
    handleLinearMotorMove,
    handleLinearMotorStop,
    siteFormDialogOpen,
    handleSiteFormDialogOpenChange,
    createForm,
    handleSubmit,
    handleCancelEdit,
    handleRevokeConfiguredPairing,
    handleRevokePairingConfirmOpenChange,
    handleConfirmRevokeConfiguredPairing,
    revokePairingConfirmOpen,
    revokePairingSiteName,
    showRevokeConfiguredPairing,
    revokeConfiguredPairingDisabled,
    revokeConfiguredPairingPending: revokeConfiguredPairing.isPending,
    isEditing,
    isSubmitting,
    updateSitePending: updateSite.isPending,
    createSitePending: createSite.isPending,
    deleteSitePending: deleteSite.isPending,
  };
}
