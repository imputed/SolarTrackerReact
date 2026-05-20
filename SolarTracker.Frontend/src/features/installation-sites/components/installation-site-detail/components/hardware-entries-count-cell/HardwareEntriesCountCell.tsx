"use client";

import { useState } from "react";
import { HardwareCountButton } from "@/features/installation-sites/components/installation-site-detail/components/hardware-count-button/HardwareCountButton";
import { PanelHardwareSummaryDialog } from "@/features/installation-sites/components/installation-site-detail/components/panel-hardware-summary-dialog/PanelHardwareSummaryDialog";
import { sumHardwareEntryCount } from "@/features/installation-sites/components/installation-site-detail/functions/sum-hardware-entry-count";
import { swallowNextDocumentClick } from "@/features/installation-sites/components/installation-site-detail/functions/swallow-next-document-click";
import type { HardwareEntriesCountCellProps } from "@/types/installation-sites/hardware-entries-count-cell-props";

export function HardwareEntriesCountCell({
  entries,
  label,
  title,
  emptyMessage,
}: HardwareEntriesCountCellProps) {
  const [dialogOpen, setDialogOpen] = useState(false);
  const count = sumHardwareEntryCount(entries);

  const handleDialogOpenChange = (open: boolean) => {
    if (!open) {
      swallowNextDocumentClick();
    }
    setDialogOpen(open);
  };

  return (
    <div
      className="inline-flex"
      onClick={(event) => event.stopPropagation()}
      onPointerDown={(event) => event.stopPropagation()}
    >
      <HardwareCountButton
        count={count}
        label={label}
        onActivate={() => setDialogOpen(true)}
      />
      <PanelHardwareSummaryDialog
        open={dialogOpen}
        onOpenChange={handleDialogOpenChange}
        title={title}
        entries={entries}
        emptyMessage={emptyMessage}
      />
    </div>
  );
}
