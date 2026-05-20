"use client";

import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import type { InstallationSiteFormDialogProps } from "@/types/installation-sites/installation-site-form-dialog-props";

export function InstallationSiteFormDialog({
  open,
  onOpenChange,
  form,
  onSubmit,
  onCancelEdit,
  onRevokeConfiguredPairing,
  showRevokeConfiguredPairing,
  revokeConfiguredPairingDisabled,
  revokeConfiguredPairingPending,
  isEditing,
  isSubmitting,
  updateSitePending,
  createSitePending,
}: InstallationSiteFormDialogProps) {
  return (
<Dialog open={open} onOpenChange={onOpenChange}>
  <DialogContent>
    <DialogHeader>
      <DialogTitle>
        {isEditing ? "Installationsort bearbeiten" : "Neuen Installationsort anlegen"}
      </DialogTitle>
      <DialogDescription>
        {isEditing
          ? "Bearbeite Name, Breiten- und Längengrad des ausgewählten Installationsorts."
          : "Lege einen neuen Installationsort an."}
      </DialogDescription>
    </DialogHeader>
    <form onSubmit={form.handleSubmit(onSubmit)} className="min-w-0 space-y-4">
      <div className="min-w-0 space-y-2">
        <Label htmlFor="site-name">Name</Label>
        <Input id="site-name" {...form.register("name")} placeholder="Dach Südseite" />
        {form.formState.errors.name && (
          <p className="text-xs text-destructive">
            {form.formState.errors.name.message}
          </p>
        )}
      </div>

      <div className="min-w-0 space-y-2">
        <Label htmlFor="site-latitude">Breitengrad</Label>
        <Input
          id="site-latitude"
          type="number"
          step="0.000001"
          {...form.register("latitude")}
        />
        {form.formState.errors.latitude && (
          <p className="text-xs text-destructive">
            {form.formState.errors.latitude.message}
          </p>
        )}
      </div>

      <div className="min-w-0 space-y-2">
        <Label htmlFor="site-longitude">Längengrad</Label>
        <Input
          id="site-longitude"
          type="number"
          step="0.000001"
          {...form.register("longitude")}
        />
        {form.formState.errors.longitude && (
          <p className="text-xs text-destructive">
            {form.formState.errors.longitude.message}
          </p>
        )}
      </div>

      <DialogFooter className="flex-col gap-3 sm:flex-col">
        {showRevokeConfiguredPairing ? (
          <Button
            type="button"
            variant="destructive"
            onClick={onRevokeConfiguredPairing}
            disabled={
              revokeConfiguredPairingDisabled ||
              revokeConfiguredPairingPending ||
              updateSitePending
            }
            className="h-auto min-w-0 w-full whitespace-normal py-2 text-center"
          >
            {revokeConfiguredPairingPending
              ? "Pairings werden gelöscht..."
              : "Konfigurierte Pairings löschen"}
          </Button>
        ) : null}
        <div className="flex w-full min-w-0 flex-col-reverse gap-2 sm:flex-row sm:justify-end">
          {isEditing && (
            <Button
              type="button"
              variant="outline"
              onClick={onCancelEdit}
              disabled={updateSitePending || revokeConfiguredPairingPending}
            >
              Abbrechen
            </Button>
          )}
          <Button
            type="submit"
            disabled={isSubmitting || revokeConfiguredPairingPending}
          >
            {isEditing
              ? updateSitePending
                ? "Wird gespeichert..."
                : "Änderungen speichern"
              : createSitePending
                ? "Wird angelegt..."
                : "Installationsort anlegen"}
          </Button>
        </div>
      </DialogFooter>
    </form>
  </DialogContent>
</Dialog>
  );
}
