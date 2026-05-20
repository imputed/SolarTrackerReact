import type { HardwareTypeCount } from "@/types/installation-sites/hardware-type-count";

export type HardwareEntriesCountCellProps = {
  entries: HardwareTypeCount[];
  label: string;
  title: string;
  emptyMessage: string;
};
