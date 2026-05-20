import { HardwareEntriesCountCell } from "@/features/installation-sites/components/installation-site-detail/components/hardware-entries-count-cell/HardwareEntriesCountCell";
import type { TiltCountButtonProps } from "@/types/installation-sites/tilt-count-button-props";

const TILT_COUNT_LABEL = "Neigungssensoren";
const TILT_COUNT_TITLE = "Neigungssensoren";
const TILT_COUNT_EMPTY_MESSAGE = "Diesem Panel ist kein Neigungssensor zugeordnet.";

export function TiltCountButton({ entries }: TiltCountButtonProps) {
  return (
    <HardwareEntriesCountCell
      entries={entries}
      label={TILT_COUNT_LABEL}
      title={TILT_COUNT_TITLE}
      emptyMessage={TILT_COUNT_EMPTY_MESSAGE}
    />
  );
}
