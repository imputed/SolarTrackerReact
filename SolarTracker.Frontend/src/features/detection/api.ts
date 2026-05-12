import { apiClient } from "@/api/client";
import type {
  CreateSolarPanelFormValues,
  SolarPanel,
  SolarPanelOptimizationState,
  SolarTrackingConfiguration,
  TrackingConfigurationFormValues,
} from "@/lib/schemas";

export interface SolarPanelListParams {
  search?: string;
  skip?: number;
  take?: number;
}

export const solarPanelsApi = {
  list: async (params: SolarPanelListParams = {}): Promise<SolarPanel[]> => {
    const search = params.search?.trim();
    const { data } = await apiClient.post<SolarPanel[]>("/solar-panels/analyze", {
      filter: search
        ? {
            kind: "predicate",
            field: 2,
            operator: 6,
            intValue: null,
            textValue: search,
          }
        : null,
      sortBy: 0,
      sortDescending: false,
      skip: params.skip ?? 0,
      take: params.take ?? 20,
    });

    return data;
  },

  get: async (id: number): Promise<SolarPanel> => {
    const { data } = await apiClient.post<SolarPanel[]>("/solar-panels/analyze", {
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

    const [panel] = data;
    if (!panel) {
      throw new Error(`Solarpanel ${id} wurde nicht gefunden.`);
    }

    return panel;
  },

  create: async (payload: CreateSolarPanelFormValues): Promise<SolarPanel> => {
    const { data } = await apiClient.post<SolarPanel>("/solar-panels/", {
      installationSiteId: payload.installationSiteId,
      serialNumber: payload.serialNumber || null,
    });
    return data;
  },

  getTrackingConfiguration: async (id: number): Promise<SolarTrackingConfiguration> => {
    const { data } = await apiClient.get<SolarTrackingConfiguration>(
      `/solar-panels/${id}/tracking-configuration/`
    );
    return data;
  },

  updateTrackingConfiguration: async (
    id: number,
    payload: TrackingConfigurationFormValues
  ): Promise<SolarTrackingConfiguration> => {
    const { data } = await apiClient.put<SolarTrackingConfiguration>(
      `/solar-panels/${id}/tracking-configuration/`,
      payload
    );
    return data;
  },

  getOptimizationState: async (id: number): Promise<SolarPanelOptimizationState> => {
    const { data } = await apiClient.get<SolarPanelOptimizationState>(
      `/solar-panels/${id}/optimization-state/`
    );
    return data;
  },

  updateOptimizationState: async (
    id: number,
    isEnabled: boolean
  ): Promise<SolarPanelOptimizationState> => {
    const { data } = await apiClient.put<SolarPanelOptimizationState>(
      `/solar-panels/${id}/optimization-state/`,
      { isEnabled }
    );
    return data;
  },
};
