import { useMutation } from "@tanstack/react-query";
import { linearMotorsApi, type LinearMotorCommand } from "./api";

export function useLinearMotorCommand() {
  return useMutation({
    mutationFn: ({ solarPanelId, command }: { solarPanelId: number; command: LinearMotorCommand }) =>
      linearMotorsApi.sendCommand(solarPanelId, command),
  });
}
