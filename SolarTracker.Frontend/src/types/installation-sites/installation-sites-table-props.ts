import type { Dispatch, SetStateAction } from "react";
import type { UseQueryResult } from "@tanstack/react-query";
import type { InstallationSite } from "@/lib/schemas";

export type InstallationSitesTableProps = {
  installationSitesQuery: UseQueryResult<InstallationSite[], Error>;
  page: number;
  pageSize: number;
  search: string;
  setSearch: (value: string) => void;
  setPage: Dispatch<SetStateAction<number>>;
  selectedSiteId: number | null;
  activePairingSiteIds: Set<number>;
  onSelectSite: (id: number) => void;
  onStartEdit: (site: InstallationSite) => void;
  onDelete: (id: number, name: string) => void;
  onOpenCreate: () => void;
  updateSitePending: boolean;
  deleteSitePending: boolean;
};
