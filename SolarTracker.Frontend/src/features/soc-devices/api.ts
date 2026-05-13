import { apiClient } from "@/api/client";
import type { SoCDevice } from "@/lib/schemas";

export const socDevicesApi = {
  list: async (): Promise<SoCDevice[]> => {
    const { data } = await apiClient.get<SoCDevice[]>("/soc-devices");
    return data;
  },
};
