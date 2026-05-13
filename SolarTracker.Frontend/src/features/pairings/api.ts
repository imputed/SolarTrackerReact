import { apiClient } from "@/api/client";
import type {
  ApproveSoCDevicePairingFormValues,
  SoCDevicePairingPending,
} from "@/lib/schemas";

export const pairingsApi = {
  listPending: async (): Promise<SoCDevicePairingPending[]> => {
    const { data } = await apiClient.get<SoCDevicePairingPending[]>(
      "/soc-pairings/pending",
    );
    return data;
  },

  approve: async (
    userCode: string,
    body: ApproveSoCDevicePairingFormValues,
  ): Promise<void> => {
    await apiClient.post(`/soc-pairings/${encodeURIComponent(userCode)}/approve`, body);
  },

  deny: async (userCode: string): Promise<void> => {
    await apiClient.post(`/soc-pairings/${encodeURIComponent(userCode)}/deny`);
  },
};
