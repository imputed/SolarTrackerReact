import { useMutation } from "@tanstack/react-query";
import { linearMotorsApi, type LinearMotorCommand } from "./api";

export function useLinearMotorCommand() {
  return useMutation({
    mutationFn: ({ id, command }: { id: number; command: LinearMotorCommand }) =>
      linearMotorsApi.sendCommand(id, command),
  });
}
