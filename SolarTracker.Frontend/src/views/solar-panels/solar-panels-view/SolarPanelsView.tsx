"use client";

import { Search } from "lucide-react";
import { PageHeader } from "@/components/shared/page-header/PageHeader";
import { Input } from "@/components/ui/input";
import {
  SolarPanelDetailCard,
  SolarPanelFormCard,
  SolarPanelMotorsCard,
  SolarPanelSensorsSection,
  SolarPanelTrackingCard,
  SolarPanelsTableCard,
  useSolarPanelsView,
} from "@/features/solar-panels";

export function SolarPanelsView() {
  const view = useSolarPanelsView();

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader title="Solarpanels" description="Konfiguration der Solarpanels">
        <div className="relative">
          <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-muted-foreground" />
          <Input
            className="w-72 pl-8"
            placeholder="Nach Seriennummer suchen..."
            value={view.search}
            onChange={(event) => {
              view.setSearch(event.target.value);
              view.setPage(1);
            }}
          />
        </div>
      </PageHeader>

      <div className="grid gap-6 lg:grid-cols-[380px_minmax(0,1fr)]">
        <SolarPanelFormCard
          editingPanelId={view.editingPanelId}
          createForm={view.createForm}
          installationSitesQuery={view.installationSitesQuery}
          installationSitesPending={view.installationSitesPending}
          hasInstallationSites={view.hasInstallationSites}
          installationSiteFormDisabled={view.installationSiteFormDisabled}
          onSubmitSolarPanel={view.onSubmitSolarPanel}
          onCancelEditSolarPanel={view.onCancelEditSolarPanel}
          createSolarPanelPending={view.createSolarPanelPending}
          updateSolarPanelPending={view.updateSolarPanelPending}
        />
        <SolarPanelsTableCard
          solarPanelsQuery={view.solarPanelsQuery}
          solarPanelsPending={view.solarPanelsPending}
          page={view.page}
          pageSize={view.pageSize}
          search={view.search}
          setPage={view.setPage}
          selectedPanelId={view.selectedPanelId}
          setSelectedPanelId={view.setSelectedPanelId}
          getInstallationSiteLabel={view.getInstallationSiteLabel}
          onStartEditSolarPanel={view.onStartEditSolarPanel}
          onDeleteSolarPanel={view.onDeleteSolarPanel}
          updateSolarPanelPending={view.updateSolarPanelPending}
          deleteSolarPanelPending={view.deleteSolarPanelPending}
        />
      </div>

      <SolarPanelDetailCard
        selectedPanelId={view.selectedPanelId}
        panelPending={view.panelPending}
        panelQuery={view.panelQuery}
        getInstallationSiteLabel={view.getInstallationSiteLabel}
      />

      <SolarPanelSensorsSection
        selectedPanelId={view.selectedPanelId}
        panelPending={view.panelPending}
        panelQuery={view.panelQuery}
      />

      <SolarPanelMotorsCard
        selectedPanelId={view.selectedPanelId}
        panelPending={view.panelPending}
        panelQuery={view.panelQuery}
      />

      <SolarPanelTrackingCard
        selectedPanelId={view.selectedPanelId}
        trackingConfigurationPending={view.trackingConfigurationPending}
        trackingConfigurationQuery={view.trackingConfigurationQuery}
        trackingForm={view.trackingForm}
        onTrackingConfigurationSubmit={view.onTrackingConfigurationSubmit}
        updateTrackingConfigurationPending={view.updateTrackingConfigurationPending}
      />
    </div>
  );
}
