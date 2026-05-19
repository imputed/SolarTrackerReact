import { useMutation } from "@tanstack/react-query";
import { linearMotorsApi } from "./api";
import type { LinearMotorCommand } from "@/types/linear-motors/linear-motor-command";

export function useLinearMotorCommand() {
  return useMutation({
    mutationFn: ({ solarPanelId, command }: { solarPanelId: number; command: LinearMotorCommand }) =>
      linearMotorsApi.sendCommand(solarPanelId, command),
  });
}
