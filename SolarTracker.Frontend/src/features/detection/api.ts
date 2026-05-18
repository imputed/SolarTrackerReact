import { apiClient } from "@/api/client";
import type {
  CreateLinearMotorFormValues,
  CreateSolarPanelFormValues,
  PanelUnitFormValues,
  SolarPanel,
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
    const { data } = await apiClient.post<SolarPanel>("/solar-panels", {
      installationSiteId: payload.installationSiteId,
      serialNumber: payload.serialNumber || null,
    });
    return data;
  },

  update: async (
    id: number,
    payload: CreateSolarPanelFormValues,
  ): Promise<void> => {
    await apiClient.put(`/solar-panels/${id}`, {
      id,
      installationSiteId: payload.installationSiteId,
      serialNumber: payload.serialNumber || null,
    });
  },

  delete: async (id: number): Promise<void> => {
    await apiClient.delete(`/solar-panels/${id}`);
  },

  updateLinearMotor: async (
    id: number,
    solarPanelId: number,
    payload: CreateLinearMotorFormValues
  ): Promise<void> => {
    await apiClient.put(`/linear-motors/${id}`, {
      id,
      solarPanelId,
      name: payload.name || null,
      moveUpGpioPin: payload.moveUpGpioPin,
      moveDownGpioPin: payload.moveDownGpioPin,
    });
  },

  updateTiltMeasuringUnit: async (
    id: number,
    solarPanelId: number,
    payload: PanelUnitFormValues
  ): Promise<void> => {
    await apiClient.put(`/tilt-measuring-units/${id}`, {
      id,
      solarPanelId,
      name: payload.name || null,
      gpioPin: payload.gpioPin,
    });
  },

  updateCurrentMeasuringUnit: async (
    id: number,
    solarPanelId: number,
    payload: PanelUnitFormValues
  ): Promise<void> => {
    await apiClient.put(`/current-measuring-units/${id}`, {
      id,
      solarPanelId,
      name: payload.name || null,
      gpioPin: payload.gpioPin,
    });
  },

  getTrackingConfiguration: async (id: number): Promise<SolarTrackingConfiguration> => {
    const { data } = await apiClient.get<SolarTrackingConfiguration>(
      `/solar-panels/${id}/tracking-configuration`,
    );
    return data;
  },

  updateTrackingConfiguration: async (
    id: number,
    payload: TrackingConfigurationFormValues
  ): Promise<SolarTrackingConfiguration> => {
    const { data } = await apiClient.put<SolarTrackingConfiguration>(
      `/solar-panels/${id}/tracking-configuration`,
      payload
    );
    return data;
  },

};
