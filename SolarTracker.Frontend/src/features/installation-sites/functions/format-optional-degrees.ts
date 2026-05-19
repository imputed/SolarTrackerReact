import { formatDegrees } from "@/features/installation-sites/functions/format-degrees";

export function formatOptionalDegrees(value: number | null) {
  return value === null ? "nicht verfügbar" : formatDegrees(value);
}
