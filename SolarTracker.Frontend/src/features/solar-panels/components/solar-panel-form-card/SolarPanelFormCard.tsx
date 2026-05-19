"use client";

import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import type { SolarPanelFormCardProps } from "@/types/solar-panels/solar-panel-form-card-props";

export function SolarPanelFormCard(props: SolarPanelFormCardProps) {
  const {
    editingPanelId,
    createForm,
    installationSitesQuery,
    installationSitesPending,
    hasInstallationSites,
    installationSiteFormDisabled,
    onSubmitSolarPanel,
    onCancelEditSolarPanel,
    createSolarPanelPending,
    updateSolarPanelPending,
  } = props;
  const installationSites = installationSitesQuery.data;
  return (
<Card>
  <CardHeader>
    <CardTitle>
      {editingPanelId !== null ? "Solarpanel bearbeiten" : "Neues Solarpanel anlegen"}
    </CardTitle>
    <CardDescription>
      {editingPanelId !== null
        ? "Bearbeite den Installationsort und die Seriennummer des Panels."
        : "Lege ein neues Solarpanel an."}
    </CardDescription>
  </CardHeader>
  <CardContent>
    <form
      onSubmit={createForm.handleSubmit(onSubmitSolarPanel)}
      className="space-y-4"
    >
      <div className="space-y-2">
        <Label htmlFor="panel-site-id">Installationsort</Label>
        <select
          id="panel-site-id"
          className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
          {...createForm.register("installationSiteId")}
          disabled={installationSiteFormDisabled}
        >
          {installationSitesPending && (
            <option value="">Installationsorte werden geladen...</option>
          )}
          {installationSites?.length === 0 && (
            <option value="">Keine Installationsorte verfügbar</option>
          )}
          {installationSites?.map((site) => (
            <option key={site.id} value={site.id}>
              {site.name}
            </option>
          ))}
        </select>
        {installationSitesQuery.isError && (
          <p className="text-xs text-destructive">
            Installationsorte konnten nicht geladen werden.
          </p>
        )}
        {hasInstallationSites && (
          <p className="text-xs text-muted-foreground">
            Auswahl per Standortname, gespeichert wird weiterhin die zugehörige ID.
          </p>
        )}
        {createForm.formState.errors.installationSiteId && (
          <p className="text-xs text-destructive">
            {createForm.formState.errors.installationSiteId.message}
          </p>
        )}
      </div>

      <div className="space-y-2">
        <Label htmlFor="panel-serial-number">Seriennummer</Label>
        <Input
          id="panel-serial-number"
          {...createForm.register("serialNumber")}
          placeholder="ST-2026-0001"
        />
      </div>

      <div className="flex gap-2">
        <Button
          type="submit"
          className="flex-1"
          disabled={
            createSolarPanelPending ||
            updateSolarPanelPending ||
            installationSiteFormDisabled
          }
        >
          {editingPanelId !== null
            ? updateSolarPanelPending
              ? "Wird gespeichert..."
              : "Änderungen speichern"
            : createSolarPanelPending
              ? "Wird angelegt..."
              : "Solarpanel anlegen"}
        </Button>
        {editingPanelId !== null && (
          <Button
            type="button"
            variant="outline"
            onClick={onCancelEditSolarPanel}
            disabled={updateSolarPanelPending}
          >
            Abbrechen
          </Button>
        )}
      </div>
    </form>
  </CardContent>
</Card>
  );
}
