import type { Dispatch, SetStateAction } from "react";
import type { UseQueryResult } from "@tanstack/react-query";
import type { SolarPanel } from "@/lib/schemas";

export type SolarPanelsTableCardProps = {
  solarPanelsQuery: UseQueryResult<SolarPanel[], Error>;
  solarPanelsPending: boolean;
  page: number;
  pageSize: number;
  search: string;
  setPage: Dispatch<SetStateAction<number>>;
  selectedPanelId: number | null;
  setSelectedPanelId: (id: number) => void;
  getInstallationSiteLabel: (installationSiteId: number) => string;
  onStartEditSolarPanel: (panel: SolarPanel) => void;
  onDeleteSolarPanel: (id: number, label: string) => void;
  updateSolarPanelPending: boolean;
  deleteSolarPanelPending: boolean;
};
