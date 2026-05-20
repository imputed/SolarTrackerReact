"use client";

import { Dialog, DialogContent, DialogHeader, DialogTitle } from "@/components/ui/dialog";
import type { PanelHardwareSummaryDialogProps } from "@/types/installation-sites/panel-hardware-summary-dialog-props";

export function PanelHardwareSummaryDialog({
  open,
  onOpenChange,
  title,
  entries,
  emptyMessage,
}: PanelHardwareSummaryDialogProps) {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent onCloseAutoFocus={(event) => event.preventDefault()}>
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
        </DialogHeader>
        {entries.length > 0 ? (
          <div className="space-y-2 text-sm">
            <div className="flex items-center justify-between px-3 text-xs font-medium text-muted-foreground">
              <span>Typ</span>
              <span>Anzahl</span>
            </div>
            <ul className="space-y-2">
              {entries.map((entry) => (
                <li
                  key={entry.type}
                  className="flex items-center justify-between rounded-md border px-3 py-2"
                >
                  <span className="font-medium">{entry.type}</span>
                  <span className="text-muted-foreground">{entry.count}</span>
                </li>
              ))}
            </ul>
          </div>
        ) : (
          <p className="text-sm text-muted-foreground">{emptyMessage}</p>
        )}
      </DialogContent>
    </Dialog>
  );
}
