import type { UseQueryResult } from "@tanstack/react-query";
import type { SolarPanel } from "@/lib/schemas";

export type SolarPanelMotorsCardProps = {
  selectedPanelId: number | null;
  panelPending: boolean;
  panelQuery: UseQueryResult<SolarPanel, Error>;
};
