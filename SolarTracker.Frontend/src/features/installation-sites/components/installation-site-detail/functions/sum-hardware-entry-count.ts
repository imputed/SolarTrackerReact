import type { HardwareTypeCount } from "@/types/installation-sites/hardware-type-count";

export function sumHardwareEntryCount(entries: ReadonlyArray<HardwareTypeCount>) {
  return entries.reduce((sum, entry) => sum + entry.count, 0);
}
