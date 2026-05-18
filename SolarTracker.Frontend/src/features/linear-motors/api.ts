import { apiClient } from "@/api/client";

export type LinearMotorCommand = "move-up" | "move-down" | "stop";

export const linearMotorsApi = {
  sendCommand: async (id: number, command: LinearMotorCommand): Promise<void> => {
    await apiClient.post(`/linear-motors/${id}/${command}`);
  },
};
