export const queryKeys = {
  dashboard: {
    all: ["dashboard"] as const,
    overview: () => [...queryKeys.dashboard.all, "overview"] as const,
  },

  installationSites: {
    all: ["installation-sites"] as const,
    list: (params?: object) =>
      [...queryKeys.installationSites.all, "list", params] as const,
    detail: (id: number) => [...queryKeys.installationSites.all, "detail", id] as const,
  },

  solarPanels: {
    all: ["solar-panels"] as const,
    list: (params?: object) =>
      [...queryKeys.solarPanels.all, "list", params] as const,
    detail: (id: number) => [...queryKeys.solarPanels.all, "detail", id] as const,
    trackingConfiguration: (id: number) =>
      [...queryKeys.solarPanels.all, "tracking-configuration", id] as const,
  },

  configuration: {
    all: ["configuration"] as const,
    schedule: () => [...queryKeys.configuration.all, "schedule"] as const,
  },

  pairings: {
    all: ["pairings"] as const,
    pending: () => [...queryKeys.pairings.all, "pending"] as const,
  },

  socDevices: {
    all: ["soc-devices"] as const,
    list: () => [...queryKeys.socDevices.all, "list"] as const,
  },
} as const;
