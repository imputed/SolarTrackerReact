"use client";

import { AlertCircle, Loader2 } from "lucide-react";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import type { EmptyStateProps } from "@/types/components/shared/empty-state-props";
import type { ErrorStateProps } from "@/types/components/shared/error-state-props";
import type { LoadingSpinnerProps } from "@/types/components/shared/loading-spinner-props";

export function LoadingSpinner({ text = "Wird geladen…", className }: LoadingSpinnerProps) {
  return (
    <div className={`flex flex-col items-center justify-center gap-2 py-12 ${className ?? ""}`}>
      <Loader2 className="h-6 w-6 animate-spin text-muted-foreground" />
      <p className="text-sm text-muted-foreground">{text}</p>
    </div>
  );
}

export function ErrorState({
  title = "Fehler",
  message = "Die Daten konnten nicht geladen werden.",
  onRetry,
}: ErrorStateProps) {
  return (
    <Card>
      <CardContent className="flex flex-col items-center justify-center gap-3 py-12">
        <AlertCircle className="h-8 w-8 text-destructive" />
        <div className="text-center">
          <p className="font-semibold">{title}</p>
          <p className="text-sm text-muted-foreground mt-1">{message}</p>
        </div>
        {onRetry && (
          <Button variant="outline" size="sm" onClick={onRetry}>
            Erneut versuchen
          </Button>
        )}
      </CardContent>
    </Card>
  );
}

export function EmptyState({ message = "Keine Einträge vorhanden." }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center justify-center gap-2 py-12 text-muted-foreground">
      <p className="text-sm">{message}</p>
    </div>
  );
}
