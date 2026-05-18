import { apiClient } from "@/api/client";

export type LinearMotorCommand = "move-up" | "move-down" | "stop";

export const linearMotorsApi = {
  sendCommand: async (solarPanelId: number, command: LinearMotorCommand): Promise<void> => {
    await apiClient.post(`/solar-panels/${solarPanelId}/${command}`);
  },
};
