import { useMutation, useQueries, useQuery, useQueryClient } from "@tanstack/react-query";
import { queryKeys } from "@/api/queryKeys";
import { installationSitesApi } from "./api";
import type { InstallationSiteListParams } from "@/types/installation-sites/installation-site-list-params";
import type { CreateInstallationSiteFormValues } from "@/lib/schemas";

export function useInstallationSites(params: InstallationSiteListParams = {}) {
  return useQuery({
    queryKey: queryKeys.installationSites.list(params),
    queryFn: () => installationSitesApi.list(params),
  });
}

export function useInstallationSite(id: number | null) {
  return useQuery({
    queryKey: queryKeys.installationSites.detail(id ?? 0),
    queryFn: () => installationSitesApi.get(id ?? 0),
    enabled: id !== null,
  });
}

export function useInstallationSitesByIds(ids: number[]) {
  const uniqueIds = [...new Set(ids)].filter((id) => id > 0);

  return useQueries({
    queries: uniqueIds.map((id) => ({
      queryKey: queryKeys.installationSites.detail(id),
      queryFn: () => installationSitesApi.get(id),
    })),
  });
}

export function useCreateInstallationSite() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: CreateInstallationSiteFormValues) =>
      installationSitesApi.create(payload),
    onSuccess: (data) => {
      queryClient.setQueryData(queryKeys.installationSites.detail(data.id), data);
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}

export function useUpdateInstallationSite() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, payload }: { id: number; payload: CreateInstallationSiteFormValues }) =>
      installationSitesApi.update(id, payload),
    onSuccess: (_data, { id }) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.detail(id) });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}

export function useDeleteInstallationSite() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => installationSitesApi.delete(id),
    onSuccess: (_data, id) => {
      queryClient.removeQueries({ queryKey: queryKeys.installationSites.detail(id) });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}

export function useRevokeConfiguredPairing() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => installationSitesApi.revokeConfiguredPairing(id),
    onSuccess: (_data, id) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.detail(id) });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.solarPanels.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.socDevices.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.pairings.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.dashboard.all });
    },
  });
}

export function useMoveInstallationSiteToOptimum() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: number) => installationSitesApi.moveToOptimum(id),
    onSuccess: (_data, id) => {
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.all });
      queryClient.invalidateQueries({ queryKey: queryKeys.installationSites.detail(id) });
    },
  });
}
