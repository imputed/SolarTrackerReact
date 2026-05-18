"use client";

import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Clock3, Link2 } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { StatCard } from "@/components/shared/StatCard";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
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
import { useOptimizationSchedule, useUpdateOptimizationSchedule } from "@/features/settings/hooks";
import { ConfigurationView } from "@/views/ConfigurationView";
import { InstallationSitesView } from "@/views/InstallationSitesView";
import { PairingsCard } from "@/views/PairingsView";
import { useUIStore, type MainSectionId } from "@/store/uiStore";
import {
  optimizationScheduleFormSchema,
  type OptimizationScheduleFormValues,
  type SolarOptimizationScheduleConfiguration,
} from "@/lib/schemas";

const homeSections: readonly MainSectionId[] = ["dashboard", "installation-sites", "configuration"];

type HomeViewProps = {
  schedule: SolarOptimizationScheduleConfiguration;
};

export function HomeView({ schedule }: HomeViewProps) {
  const setActiveMainSection = useUIStore((state) => state.setActiveMainSection);

  useEffect(() => {
    const scrollContainer = document.querySelector<HTMLElement>("[data-main-scroll-container]");
    const sectionElements = homeSections
      .map((sectionId) => document.getElementById(sectionId))
      .filter((element): element is HTMLElement => element !== null);

    const updateActiveSection = () => {
      if (scrollContainer === null || sectionElements.length === 0) {
        return;
      }

      const activationLine = scrollContainer.scrollTop + scrollContainer.clientHeight * 0.3;
      const activeSection =
        sectionElements.findLast((sectionElement) => sectionElement.offsetTop <= activationLine) ??
        sectionElements[0];

      if (homeSections.includes(activeSection.id as MainSectionId)) {
        setActiveMainSection(activeSection.id as MainSectionId);
      }
    };

    const initialHashSection = window.location.hash.slice(1);
    if (homeSections.includes(initialHashSection as MainSectionId)) {
      setActiveMainSection(initialHashSection as MainSectionId);
    } else {
      setActiveMainSection("dashboard");
    }

    updateActiveSection();

    scrollContainer?.addEventListener("scroll", updateActiveSection, { passive: true });
    window.addEventListener("resize", updateActiveSection);
    window.addEventListener("hashchange", updateActiveSection);

    return () => {
      scrollContainer?.removeEventListener("scroll", updateActiveSection);
      window.removeEventListener("resize", updateActiveSection);
      window.removeEventListener("hashchange", updateActiveSection);
    };
  }, [setActiveMainSection]);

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

function DashboardSection({ schedule }: HomeViewProps) {
  const [scheduleDialogOpen, setScheduleDialogOpen] = useState(false);
  const scheduleQuery = useOptimizationSchedule(schedule);
  const updateSchedule = useUpdateOptimizationSchedule();
  const currentSchedule = scheduleQuery.data ?? schedule;

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isDirty },
  } = useForm<OptimizationScheduleFormValues>({
    resolver: zodResolver(optimizationScheduleFormSchema),
    defaultValues: currentSchedule,
  });

  useEffect(() => {
    reset(currentSchedule);
  }, [currentSchedule, reset]);

  const handleOpenScheduleDialog = () => {
    reset(currentSchedule);
    setScheduleDialogOpen(true);
  };

  const handleScheduleDialogOpenChange = (open: boolean) => {
    if (!open && updateSchedule.isPending) {
      return;
    }

    setScheduleDialogOpen(open);
    if (!open) {
      reset(currentSchedule);
    }
  };

  const handleScheduleSubmit = (values: OptimizationScheduleFormValues) => {
    updateSchedule.mutate(values, {
      onSuccess: (updatedSchedule) => {
        reset(updatedSchedule);
        setScheduleDialogOpen(false);
      },
    });
  };

  return (
    <>
      <PageHeader
        title="Dashboard"
        description="Live-Status der Verbindung zwischen Frontend und SolarTracker.Backend."
      />

      <div className="grid gap-4 md:grid-cols-2">
        <StatCard
          title="Backend-Status"
          value="Verbunden"
          icon={Link2}
          description="Verbindung aktiv."
        />
        <Card className="animate-fade-in">
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm font-medium">Optimierungsintervall</CardTitle>
            <Clock3 className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent className="flex h-[calc(100%-3.5rem)] flex-col">
            <div className="text-2xl font-bold">{currentSchedule.intervalMinutes} min</div>
            <p className="mt-1 text-xs text-muted-foreground">Aktuell konfiguriert.</p>
            <div className="mt-auto flex justify-end pt-4">
              <Button type="button" variant="outline" size="sm" onClick={handleOpenScheduleDialog}>
                Edit
              </Button>
            </div>
          </CardContent>
        </Card>
      </div>

      <Dialog open={scheduleDialogOpen} onOpenChange={handleScheduleDialogOpenChange}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Solar Optimization Schedule</DialogTitle>
            <DialogDescription>Konfiguriere das globale Optimierungsintervall.</DialogDescription>
          </DialogHeader>
          <form onSubmit={handleSubmit(handleScheduleSubmit)} className="space-y-4">
            <div className="space-y-2">
              <Label htmlFor="dashboard-interval-minutes">Intervall in Minuten</Label>
              <Input
                id="dashboard-interval-minutes"
                type="number"
                min="1"
                {...register("intervalMinutes")}
              />
              {errors.intervalMinutes && (
                <p className="text-xs text-destructive">{errors.intervalMinutes.message}</p>
              )}
            </div>
            <DialogFooter className="gap-2 sm:gap-0">
              <Button
                type="button"
                variant="outline"
                onClick={() => handleScheduleDialogOpenChange(false)}
                disabled={updateSchedule.isPending}
              >
                Abbrechen
              </Button>
              <Button type="submit" disabled={!isDirty || updateSchedule.isPending}>
                {updateSchedule.isPending ? "Wird gespeichert..." : "Speichern"}
              </Button>
            </DialogFooter>
          </form>
        </DialogContent>
      </Dialog>
    </>
  );
}
