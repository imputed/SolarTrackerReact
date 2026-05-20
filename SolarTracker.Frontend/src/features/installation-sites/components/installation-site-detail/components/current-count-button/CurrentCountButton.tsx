import { HardwareEntriesCountCell } from "@/features/installation-sites/components/installation-site-detail/components/hardware-entries-count-cell/HardwareEntriesCountCell";
import type { CurrentCountButtonProps } from "@/types/installation-sites/current-count-button-props";

const CURRENT_COUNT_LABEL = "Stromsensoren";
const CURRENT_COUNT_TITLE = "Stromsensoren";
const CURRENT_COUNT_EMPTY_MESSAGE = "Diesem Panel ist kein Stromsensor zugeordnet.";

export function CurrentCountButton({ entries }: CurrentCountButtonProps) {
  return (
    <HardwareEntriesCountCell
      entries={entries}
      label={CURRENT_COUNT_LABEL}
      title={CURRENT_COUNT_TITLE}
      emptyMessage={CURRENT_COUNT_EMPTY_MESSAGE}
    />
  );
}
