import { apiClient } from "@/api/client";
import {
  livePanelInstrumentationSchema,
  type LivePanelInstrumentation,
} from "@/lib/schemas";

export const instrumentationApi = {
  readLivePanelInstrumentation: async (
    solarPanelId: number,
  ): Promise<LivePanelInstrumentation> => {
    const { data } = await apiClient.post<unknown>(
      `/solar-panels/${solarPanelId}/live-instrumentation`,
    );
    return livePanelInstrumentationSchema.parse(data);
  },
};
