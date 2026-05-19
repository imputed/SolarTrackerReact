import type { UseQueryResult } from "@tanstack/react-query";
import type { SolarPanel } from "@/lib/schemas";

export type SolarPanelSensorsSectionProps = {
  selectedPanelId: number | null;
  panelPending: boolean;
  panelQuery: UseQueryResult<SolarPanel, Error>;
};
