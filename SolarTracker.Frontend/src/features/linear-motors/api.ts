import { apiClient } from "@/api/client";
import type { LinearMotorCommand } from "@/types/linear-motors/linear-motor-command";

export const linearMotorsApi = {
  sendCommand: async (solarPanelId: number, command: LinearMotorCommand): Promise<void> => {
    await apiClient.post(`/solar-panels/${solarPanelId}/${command}`);
  },
};
