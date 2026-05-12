import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import { solarPanelsApi, type SolarPanelListParams } from "./api";
import type {
  CreateSolarPanelFormValues,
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
        throw new Error("Es wurde kein Solarpanel ausgewaehlt.");
      }

      return solarPanelsApi.updateTrackingConfiguration(id, payload);
    },
    onSuccess: (data) => {
      queryClient.setQueryData(queryKeys.solarPanels.trackingConfiguration(data.solarPanelId), data);
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(data.solarPanelId) });
    },
  });
}

export function useSolarPanelOptimizationState(id: number | null) {
  return useQuery({
    queryKey: queryKeys.solarPanels.optimizationState(id ?? 0),
    queryFn: () => solarPanelsApi.getOptimizationState(id ?? 0),
    enabled: id !== null,
  });
}

export function useUpdateSolarPanelOptimizationState(id: number | null) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (isEnabled: boolean) => {
      if (id === null) {
        throw new Error("Es wurde kein Solarpanel ausgewaehlt.");
      }

      return solarPanelsApi.updateOptimizationState(id, isEnabled);
    },
    onSuccess: (data) => {
      queryClient.setQueryData(queryKeys.solarPanels.optimizationState(data.solarPanelId), data);
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.detail(data.solarPanelId) });
    },
  });
}
