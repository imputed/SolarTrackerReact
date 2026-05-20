import { apiClient } from "@/api/client";
import type { CreateInstallationSiteFormValues, InstallationSite } from "@/lib/schemas";
import type { InstallationSiteListParams } from "@/types/installation-sites/installation-site-list-params";

export const installationSitesApi = {
  list: async (params: InstallationSiteListParams = {}): Promise<InstallationSite[]> => {
    const search = params.search?.trim();
    const { data } = await apiClient.post<InstallationSite[]>("/installation-sites/analyze", {
      filter: search
        ? {
            kind: "predicate",
            field: 1,
            operator: 6,
            intValue: null,
            textValue: search,
          }
        : null,
      sortBy: 1,
      sortDescending: false,
      skip: params.skip ?? 0,
      take: params.take ?? 20,
    });

    return data;
  },

  get: async (id: number): Promise<InstallationSite> => {
    const { data } = await apiClient.post<InstallationSite[]>("/installation-sites/analyze", {
      filter: {
        kind: "predicate",
        field: 0,
        operator: 0,
        intValue: id,
        textValue: null,
      },
      sortBy: 0,
      sortDescending: false,
      skip: 0,
      take: 1,
    });

    const [site] = data;
    if (!site) {
      throw new Error(`Installationsort ${id} wurde nicht gefunden.`);
    }

    return site;
  },

  create: async (payload: CreateInstallationSiteFormValues): Promise<InstallationSite> => {
    const { data } = await apiClient.post<InstallationSite>("/installation-sites", payload);
    return data;
  },

  update: async (
    id: number,
    payload: CreateInstallationSiteFormValues,
  ): Promise<void> => {
    await apiClient.put(`/installation-sites/${id}`, {
      id,
      name: payload.name,
      latitude: payload.latitude,
      longitude: payload.longitude,
    });
  },

  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/installation-sites/${id}`);
  },

  revokeConfiguredPairing: async (id: number): Promise<void> => {
    await apiClient.delete(`/installation-sites/${id}/configured-pairing`);
  },

  moveToOptimum: async (id: number): Promise<void> => {
    await apiClient.post(`/installation-sites/${id}/move-to-optimum`);
  },
};
