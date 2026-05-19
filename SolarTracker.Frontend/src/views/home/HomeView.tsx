"use client";

import { ConfigurationView } from "@/views/configuration/ConfigurationView";
import { InstallationSitesView } from "@/views/installation-sites/installation-sites-view/InstallationSitesView";
import { PairingsCard } from "@/features/pairings";
import { DashboardSection } from "@/features/home/components/dashboard-section/DashboardSection";
import { useHomeMainSectionScroll } from "@/features/home/hooks/use-home-main-section-scroll";
import type { HomeViewProps } from "@/types/views/home-view";

export function HomeView({ schedule }: HomeViewProps) {
  useHomeMainSectionScroll();

  return (
    <div className="space-y-16 animate-fade-in">
      <section id="dashboard" className="scroll-mt-8 space-y-6">
        <DashboardSection schedule={schedule} />
      </section>

      <section id="installation-sites" className="scroll-mt-8">
        <InstallationSitesView />
      </section>

      <section id="configuration" className="scroll-mt-8 space-y-6 pb-8">
        <ConfigurationView />
        <PairingsCard />
      </section>
    </div>
  );
}
