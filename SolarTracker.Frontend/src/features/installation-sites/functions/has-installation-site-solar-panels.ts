import type { InstallationSite } from "@/lib/schemas";

export function hasInstallationSiteSolarPanels(site: InstallationSite) {
  return site.solarPanels.length > 0;
}
