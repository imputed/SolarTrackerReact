import type { UseQueryResult } from "@tanstack/react-query";
import type { InstallationSite, LivePanelInstrumentation } from "@/lib/schemas";
import type { LinearMotorCommand } from "@/types/linear-motors/linear-motor-command";
import type { LinearMotorFlags } from "@/types/installation-sites/linear-motor-flags";
import type { LinearMotorPendingCommands } from "@/types/installation-sites/linear-motor-pending-commands";

type InstallationSitePanel = InstallationSite["solarPanels"][number];

export type InstallationSiteDetailProps = {
  siteQuery: UseQueryResult<InstallationSite, Error>;
  pairingDeviceName: string | null;
  isSelectedSiteConnected: boolean;
  selectedPanelId: number | null;
  selectedPanel: InstallationSitePanel | null;
  onSelectPanel: (id: number) => void;
  panelInstrumentationReading: LivePanelInstrumentation | null;
  panelInstrumentationMessage: string | null;
  isLiveMeasurementDisabled: boolean;
  onReadPanelInstrumentation: () => void;
  linearMotorMessage: string | null;
  linearMotorPendingCommands: LinearMotorPendingCommands;
  linearMotorCooldowns: LinearMotorFlags;
  activeLinearMotors: LinearMotorFlags;
  onLinearMotorMove: (panelId: number, command: Exclude<LinearMotorCommand, "stop">) => void;
  onLinearMotorStop: (panelId: number, automatic: boolean) => void;
};
