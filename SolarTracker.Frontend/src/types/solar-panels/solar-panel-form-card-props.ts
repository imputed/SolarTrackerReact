import type { UseFormReturn } from "react-hook-form";
import type { UseQueryResult } from "@tanstack/react-query";
import type { CreateSolarPanelFormValues, InstallationSite } from "@/lib/schemas";

export type SolarPanelFormCardProps = {
  editingPanelId: number | null;
  createForm: UseFormReturn<CreateSolarPanelFormValues>;
  installationSitesQuery: UseQueryResult<InstallationSite[], Error>;
  installationSitesPending: boolean;
  hasInstallationSites: boolean;
  installationSiteFormDisabled: boolean;
  onSubmitSolarPanel: (values: CreateSolarPanelFormValues) => void;
  onCancelEditSolarPanel: () => void;
  createSolarPanelPending: boolean;
  updateSolarPanelPending: boolean;
};
