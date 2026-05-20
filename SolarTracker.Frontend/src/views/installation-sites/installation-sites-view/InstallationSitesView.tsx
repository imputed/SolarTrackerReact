"use client";

import { Search } from "lucide-react";
import { PageHeader } from "@/components/shared/page-header/PageHeader";
import { Input } from "@/components/ui/input";
import {
  InstallationSiteDetail,
  InstallationSiteFormDialog,
  InstallationSitesTable,
  RevokeConfiguredPairingDialog,
  useInstallationSitesView,
} from "@/features/installation-sites";

export function InstallationSitesView() {
  const view = useInstallationSitesView();

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader title="Installationsorte" description="Konfiguration der Installationsorte">
        <div className="relative">
          <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-muted-foreground" />
          <Input
            className="w-72 pl-8"
            placeholder="Nach Name suchen..."
            value={view.search}
            onChange={(event) => {
              view.setSearch(event.target.value);
              view.setPage(1);
            }}
          />
        </div>
      </PageHeader>

      <div className="space-y-6">
        <div className="space-y-4">
          <InstallationSitesTable
            installationSitesQuery={view.installationSitesQuery}
            page={view.page}
            pageSize={view.pageSize}
            search={view.search}
            setSearch={view.setSearch}
            setPage={view.setPage}
            selectedSiteId={view.selectedSiteId}
            activePairingSiteIds={view.activePairingSiteIds}
            onSelectSite={view.handleSelectSite}
            onStartEdit={view.handleStartEdit}
            onDelete={view.handleDelete}
            onOpenCreate={view.handleOpenCreate}
            updateSitePending={view.updateSitePending}
            deleteSitePending={view.deleteSitePending}
          />
        </div>

        {view.selectedSiteId !== null && (
          <InstallationSiteDetail
            siteQuery={view.siteQuery}
            pairingDeviceName={view.selectedSitePairingDeviceName}
            isSelectedSiteConnected={view.isSelectedSiteConnected}
            selectedPanelId={view.selectedPanelId}
            selectedPanel={view.selectedPanel}
            onSelectPanel={view.handleSelectPanel}
            panelInstrumentationReading={view.panelInstrumentationReading}
            panelInstrumentationMessage={view.panelInstrumentationMessage}
            isLiveMeasurementDisabled={view.isLiveMeasurementDisabled}
            onReadPanelInstrumentation={view.handleReadPanelInstrumentation}
            linearMotorMessage={view.linearMotorMessage}
            linearMotorPendingCommands={view.linearMotorPendingCommands}
            linearMotorCooldowns={view.linearMotorCooldowns}
            activeLinearMotors={view.activeLinearMotors}
            onLinearMotorMove={view.handleLinearMotorMove}
            onLinearMotorStop={view.handleLinearMotorStop}
          />
        )}
      </div>

      <InstallationSiteFormDialog
        open={view.siteFormDialogOpen}
        onOpenChange={view.handleSiteFormDialogOpenChange}
        form={view.createForm}
        onSubmit={view.handleSubmit}
        onCancelEdit={view.handleCancelEdit}
        onRevokeConfiguredPairing={view.handleRevokeConfiguredPairing}
        showRevokeConfiguredPairing={view.showRevokeConfiguredPairing}
        revokeConfiguredPairingDisabled={view.revokeConfiguredPairingDisabled}
        revokeConfiguredPairingPending={view.revokeConfiguredPairingPending}
        isEditing={view.isEditing}
        isSubmitting={view.isSubmitting}
        updateSitePending={view.updateSitePending}
        createSitePending={view.createSitePending}
      />

      <RevokeConfiguredPairingDialog
        open={view.revokePairingConfirmOpen}
        onOpenChange={view.handleRevokePairingConfirmOpenChange}
        siteName={view.revokePairingSiteName}
        pending={view.revokeConfiguredPairingPending}
        onConfirm={view.handleConfirmRevokeConfiguredPairing}
      />
    </div>
  );
}
