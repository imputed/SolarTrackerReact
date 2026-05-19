import type { LucideIcon } from "lucide-react";
import type { StatCardTrend } from "@/types/components/shared/stat-card-trend";

export type StatCardProps = {
  title: string;
  value: string | number;
  description?: string;
  icon: LucideIcon;
  trend?: StatCardTrend;
  className?: string;
};
