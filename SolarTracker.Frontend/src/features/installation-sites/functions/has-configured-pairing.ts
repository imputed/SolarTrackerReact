import type { InstallationSite } from "@/lib/schemas";

export function hasConfiguredPairing(site: InstallationSite) {
  return site.solarPanels.some((panel) => panel.hardwareConfigurationGuid.trim().length > 0);
}
