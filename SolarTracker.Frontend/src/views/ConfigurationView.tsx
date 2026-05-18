"use client";

import { PageHeader } from "@/components/shared/PageHeader";

export function ConfigurationView() {
  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="Konfiguration"
        description="Globale Einstellungen und Pairing-Verwaltung."
      />
    </div>
  );
}
