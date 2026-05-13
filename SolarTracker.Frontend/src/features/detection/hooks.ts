import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import { solarPanelsApi, type SolarPanelListParams } from "./api";
import type {
  CreateLinearMotorFormValues,
  CreateSolarPanelFormValues,
  PanelUnitFormValues,
  TrackingConfigurationFormValues,
} from "@/lib/schemas";

export function useSolarPanels(params: SolarPanelListParams = {}) {
  return useQuery({
    queryKey: queryKeys.solarPanels.list(params),
    queryFn: () => solarPanelsApi.list(params),
  });
}

export function useSolarPanel(id: number | null) {
  return useQuery({
    queryKey: queryKeys.solarPanels.detail(id ?? 0),
    queryFn: () => solarPanelsApi.get(id ?? 0),
    enabled: id !== null,
  });
}

export function useCreateSolarPanel() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateSolarPanelFormValues) => solarPanelsApi.create(payload),
    onSuccess: (data) => {
      queryClient.setQueryData(queryKeys.solarPanels.detail(data.id), data);
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({
        queryKey: queryKeys.installationSites.detail(data.installationSiteId),
      });
    },
  });
}

export function useUpdateSolarPanel() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: CreateSolarPanelFormValues }) =>
      solarPanelsApi.update(id, payload),
    onSuccess: (_data, { id }) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(id) });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}

export function useDeleteSolarPanel() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => solarPanelsApi.delete(id),
    onSuccess: (_data, id) => {
      queryClient.removeQueries({ queryKey: queryKeys.solarPanels.detail(id) });
      queryClient.removeQueries({ queryKey: queryKeys.solarPanels.trackingConfiguration(id) });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}

export function useCreateLinearMotor(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateLinearMotorFormValues) => {
      if (solarPanelId === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.createLinearMotor(solarPanelId, payload);
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(data.solarPanelId) });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useUpdateLinearMotor(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: CreateLinearMotorFormValues }) => {
      if (solarPanelId === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.updateLinearMotor(id, solarPanelId, payload);
    },
    onSuccess: () => {
      if (solarPanelId !== null) {
        queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(solarPanelId) });
      }
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useDeleteLinearMotor(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => solarPanelsApi.deleteLinearMotor(id),
    onSuccess: () => {
      if (solarPanelId !== null) {
        queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(solarPanelId) });
      }
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useCreateTiltMeasuringUnit(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: PanelUnitFormValues) => {
      if (solarPanelId === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.createTiltMeasuringUnit(solarPanelId, payload);
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(data.solarPanelId) });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useUpdateTiltMeasuringUnit(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: PanelUnitFormValues }) => {
      if (solarPanelId === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.updateTiltMeasuringUnit(id, solarPanelId, payload);
    },
    onSuccess: () => {
      if (solarPanelId !== null) {
        queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(solarPanelId) });
      }
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useDeleteTiltMeasuringUnit(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => solarPanelsApi.deleteTiltMeasuringUnit(id),
    onSuccess: () => {
      if (solarPanelId !== null) {
        queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(solarPanelId) });
      }
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useCreateCurrentMeasuringUnit(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: PanelUnitFormValues) => {
      if (solarPanelId === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.createCurrentMeasuringUnit(solarPanelId, payload);
    },
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(data.solarPanelId) });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useUpdateCurrentMeasuringUnit(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: PanelUnitFormValues }) => {
      if (solarPanelId === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.updateCurrentMeasuringUnit(id, solarPanelId, payload);
    },
    onSuccess: () => {
      if (solarPanelId !== null) {
        queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(solarPanelId) });
      }
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useDeleteCurrentMeasuringUnit(solarPanelId: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => solarPanelsApi.deleteCurrentMeasuringUnit(id),
    onSuccess: () => {
      if (solarPanelId !== null) {
        queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(solarPanelId) });
      }
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
    },
  });
}

export function useSolarTrackingConfiguration(id: number | null) {
  return useQuery({
    queryKey: queryKeys.solarPanels.trackingConfiguration(id ?? 0),
    queryFn: () => solarPanelsApi.getTrackingConfiguration(id ?? 0),
    enabled: id !== null,
  });
}

export function useUpdateSolarTrackingConfiguration(id: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: TrackingConfigurationFormValues) => {
      if (id === null) {
        throw new Error("Es wurde kein Solarpanel ausgewählt.");
      }

      return solarPanelsApi.updateTrackingConfiguration(id, payload);
    },
    onSuccess: (data) => {
      queryClient.setQueryData(queryKeys.solarPanels.trackingConfiguration(data.solarPanelId), data);
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(data.solarPanelId) });
    },
  });
}

