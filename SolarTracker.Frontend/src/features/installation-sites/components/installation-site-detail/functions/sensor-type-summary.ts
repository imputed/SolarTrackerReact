import type { HardwareTypeCount } from "@/types/installation-sites/hardware-type-count";

export function sensorTypeSummary(
  unit: { name: string | null } | null | undefined
): HardwareTypeCount[] {
  if (!unit) {
    return [];
  }

  const type = unit.name?.trim() || "Unbekannt";
  return [{ type, count: 1 }];
}
