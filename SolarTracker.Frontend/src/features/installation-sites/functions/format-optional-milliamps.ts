import { formatMilliamps } from "@/features/installation-sites/functions/format-milliamps";

export function formatOptionalMilliamps(value: number | null) {
  return value === null ? "nicht verfügbar" : formatMilliamps(value);
}
