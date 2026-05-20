import { HardwareEntriesCountCell } from "@/features/installation-sites/components/installation-site-detail/components/hardware-entries-count-cell/HardwareEntriesCountCell";
import type { MotorCountButtonProps } from "@/types/installation-sites/motor-count-button-props";

const MOTOR_COUNT_LABEL = "Motoren";
const MOTOR_COUNT_TITLE = "Linearmotoren";
const MOTOR_COUNT_EMPTY_MESSAGE =
  "Diesem Panel sind keine Linearmotoren zugeordnet.";

export function MotorCountButton({ entries }: MotorCountButtonProps) {
  return (
    <HardwareEntriesCountCell
      entries={entries}
      label={MOTOR_COUNT_LABEL}
      title={MOTOR_COUNT_TITLE}
      emptyMessage={MOTOR_COUNT_EMPTY_MESSAGE}
    />
  );
}
