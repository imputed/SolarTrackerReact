"use client";

import { AlertTriangle } from "lucide-react";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import type { RevokeConfiguredPairingDialogProps } from "@/types/installation-sites/revoke-configured-pairing-dialog-props";

export function RevokeConfiguredPairingDialog({
  open,
  onOpenChange,
  siteName,
  pending,
  onConfirm,
}: RevokeConfiguredPairingDialogProps) {
  return (
    <AlertDialog open={open} onOpenChange={onOpenChange}>
      <AlertDialogContent>
        <AlertDialogHeader>
          <div className="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-destructive/10 sm:mx-0">
            <AlertTriangle className="h-6 w-6 text-destructive" aria-hidden />
          </div>
          <AlertDialogTitle>Konfigurierte Pairings löschen?</AlertDialogTitle>
          <AlertDialogDescription className="space-y-2 text-left">
            <span className="block">
              Für <span className="font-medium text-foreground">{siteName}</span> werden alle
              konfigurierten Pairings entfernt.
            </span>
            <span className="block">
              Das SoC-Gerät wird getrennt und alle Solarpanels dieses Installationsorts werden
              gelöscht. Ein erneutes Pairing legt die Panels neu an.
            </span>
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel disabled={pending}>Abbrechen</AlertDialogCancel>
          <AlertDialogAction
            className="bg-destructive text-destructive-foreground hover:bg-destructive/90"
            disabled={pending}
            onClick={(event) => {
              event.preventDefault();
              onConfirm();
            }}
          >
            {pending ? "Wird gelöscht..." : "Pairings löschen"}
          </AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
