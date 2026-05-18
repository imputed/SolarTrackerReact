import { useMutation } from "@tanstack/react-query";
import { instrumentationApi } from "./api";

export function useLivePanelInstrumentation() {
  return useMutation({
    mutationFn: (solarPanelId: number) =>
      instrumentationApi.readLivePanelInstrumentation(solarPanelId),
  });
}
