import type { HardwareTypeCount } from "@/types/installation-sites/hardware-type-count";

export function groupHardwareByType(
  items: ReadonlyArray<{ name: string | null }>
): HardwareTypeCount[] {
  const counts = new Map<string, number>();

  for (const item of items) {
    const type = item.name?.trim() || "Unbekannt";
    counts.set(type, (counts.get(type) ?? 0) + 1);
  }

  return [...counts.entries()]
    .map(([type, count]) => ({ type, count }))
    .sort((left, right) => left.type.localeCompare(right.type, "de"));
}
