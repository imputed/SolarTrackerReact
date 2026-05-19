import type { SoCDevicePairingPending } from "@/lib/schemas";
import type { InstallationSiteSummary } from "@/types/installation-sites/installation-site-summary";

export type PendingPairingCardProps = {
  pairing: SoCDevicePairingPending;
  installationSites: ReadonlyArray<InstallationSiteSummary>;
  installationSitesLoading: boolean;
  installationSitesError: boolean;
};
