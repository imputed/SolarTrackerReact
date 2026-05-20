import { Info } from "lucide-react";
import { Button } from "@/components/ui/button";
import type { HardwareCountButtonProps } from "@/types/installation-sites/hardware-count-button-props";

export function HardwareCountButton({ count, label, onActivate }: HardwareCountButtonProps) {
  return (
    <Button
      type="button"
      variant="outline"
      size="sm"
      title={`${label}: ${count}`}
      aria-label={`${label}: ${count}. Details anzeigen.`}
      className="h-8 gap-1.5 px-2.5 font-semibold tabular-nums shadow-sm"
      onClick={(event) => {
        event.stopPropagation();
        onActivate();
      }}
    >
      <span>{count}</span>
      <Info className="h-3.5 w-3.5 shrink-0 text-muted-foreground" aria-hidden />
    </Button>
  );
}
