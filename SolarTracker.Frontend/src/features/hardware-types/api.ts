import { apiClient } from "@/api/client";
import { hardwareTypeSchema, type HardwareType } from "@/lib/schemas";
import { z } from "zod";

const hardwareTypeListSchema = z.array(hardwareTypeSchema);

export const hardwareTypesApi = {
  list: async (): Promise<HardwareType[]> => {
    const { data } = await apiClient.get<unknown>("/hardware-types");
    return hardwareTypeListSchema.parse(data);
  },
};
