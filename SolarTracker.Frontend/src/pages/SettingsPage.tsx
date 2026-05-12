import { useEffect } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Save } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState } from "@/components/shared/States";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  useOptimizationSchedule,
  useUpdateOptimizationSchedule,
} from "@/features/settings/hooks";
import {
  optimizationScheduleFormSchema,
  type OptimizationScheduleFormValues,
} from "@/lib/schemas";

export function SettingsPage() {
  const { data: schedule, isLoading, isError, refetch, error } = useOptimizationSchedule();
  const updateSchedule = useUpdateOptimizationSchedule();

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isDirty },
  } = useForm<OptimizationScheduleFormValues>({
    resolver: zodResolver(optimizationScheduleFormSchema),
    defaultValues: {
      intervalMinutes: 15,
    },
  });

  useEffect(() => {
    if (schedule) {
      reset(schedule);
    }
  }, [schedule, reset]);

  const onSubmit = (values: OptimizationScheduleFormValues) => {
    updateSchedule.mutate(values, {
      onSuccess: () => reset(values),
    });
  };

  if (isLoading) return <LoadingSpinner text="Konfiguration wird geladen..." />;
  if (isError) return <ErrorState message={error.message} onRetry={refetch} />;

  return (
    <div className="space-y-6 animate-fade-in max-w-2xl">
      <PageHeader
        title="Konfiguration"
        description="Globale Solar-Optimierungsparameter mit dem Backend synchronisieren."
      />

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
        <Card>
          <CardHeader>
            <CardTitle className="text-base">Solar Optimization Schedule</CardTitle>
            <CardDescription>
              Arbeitet direkt gegen <code>GET/PUT /api/solar-optimization-schedule/</code>.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label htmlFor="intervalMinutes">Intervall in Minuten</Label>
              <Input
                id="intervalMinutes"
                type="number"
                min="1"
                {...register("intervalMinutes")}
              />
              {errors.intervalMinutes && (
                <p className="text-xs text-destructive">{errors.intervalMinutes.message}</p>
              )}
            </div>
          </CardContent>
        </Card>

        <div className="flex justify-end">
          <Button
            type="submit"
            disabled={!isDirty || updateSchedule.isPending}
            className="gap-2"
          >
            <Save className="h-4 w-4" />
            {updateSchedule.isPending ? "Wird gespeichert..." : "Speichern"}
          </Button>
        </div>
      </form>
    </div>
  );
}
