"use client";

import { PageHeader } from "@/components/shared/page-header/PageHeader";
import { PairingsCard } from "@/features/pairings";

export function PairingsView() {
  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="SoC-Pairings"
        description="Neue SoC-Geräte freigeben oder ablehnen. Bekannte Geräte werden ohne Rückfrage erneut verbunden."
      />

      <PairingsCard />
    </div>
  );
}
