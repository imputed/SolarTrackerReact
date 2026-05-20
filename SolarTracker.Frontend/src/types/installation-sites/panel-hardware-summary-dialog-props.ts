import type { HardwareTypeCount } from "@/types/installation-sites/hardware-type-count";

export type PanelHardwareSummaryDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  title: string;
  entries: HardwareTypeCount[];
  emptyMessage: string;
};
