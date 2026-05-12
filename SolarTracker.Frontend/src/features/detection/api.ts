import { apiClient } from "@/api/client";
import type {
  CreateLinearMotorFormValues,
  CreateSolarPanelFormValues,
  CurrentMeasuringUnit,
  LinearMotor,
  PanelUnitFormValues,
  SolarPanel,
  SolarPanelOptimizationState,
  SolarTrackingConfiguration,
  TrackingConfigurationFormValues,
  TiltMeasuringUnit,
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

  createLinearMotor: async (
    solarPanelId: number,
    payload: CreateLinearMotorFormValues
  ): Promise<LinearMotor> => {
    const { data } = await apiClient.post<LinearMotor>("/linear-motors/", {
      solarPanelId,
      name: payload.name || null,
      moveUpGpioPin: payload.moveUpGpioPin,
      moveDownGpioPin: payload.moveDownGpioPin,
    });
    return data;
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

  deleteLinearMotor: async (id: number): Promise<void> => {
    await apiClient.delete(`/linear-motors/${id}`);
  },

  createTiltMeasuringUnit: async (
    solarPanelId: number,
    payload: PanelUnitFormValues
  ): Promise<TiltMeasuringUnit> => {
    const { data } = await apiClient.post<TiltMeasuringUnit>("/tilt-measuring-units/", {
      solarPanelId,
      name: payload.name || null,
      gpioPin: payload.gpioPin,
    });
    return data;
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

  deleteTiltMeasuringUnit: async (id: number): Promise<void> => {
    await apiClient.delete(`/tilt-measuring-units/${id}`);
  },

  createCurrentMeasuringUnit: async (
    solarPanelId: number,
    payload: PanelUnitFormValues
  ): Promise<CurrentMeasuringUnit> => {
    const { data } = await apiClient.post<CurrentMeasuringUnit>("/current-measuring-units/", {
      solarPanelId,
      name: payload.name || null,
      gpioPin: payload.gpioPin,
    });
    return data;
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

  deleteCurrentMeasuringUnit: async (id: number): Promise<void> => {
    await apiClient.delete(`/current-measuring-units/${id}`);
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
