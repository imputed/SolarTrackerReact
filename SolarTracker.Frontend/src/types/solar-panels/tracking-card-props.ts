import type { UseFormReturn } from "react-hook-form";
import type { UseQueryResult } from "@tanstack/react-query";
import type { SolarTrackingConfiguration, TrackingConfigurationFormValues } from "@/lib/schemas";

export type SolarPanelTrackingCardProps = {
  selectedPanelId: number | null;
  trackingConfigurationPending: boolean;
  trackingConfigurationQuery: UseQueryResult<SolarTrackingConfiguration, Error>;
  trackingForm: UseFormReturn<TrackingConfigurationFormValues>;
  onTrackingConfigurationSubmit: (values: TrackingConfigurationFormValues) => void;
  updateTrackingConfigurationPending: boolean;
};
