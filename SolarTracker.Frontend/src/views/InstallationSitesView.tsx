"use client";

import { useMemo, useState } from "react";
import Link from "next/link";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { ArrowRight, Plus, Search } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/States";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import {
  useCreateInstallationSite,
  useDeleteInstallationSite,
  useInstallationSite,
  useInstallationSites,
  useUpdateInstallationSite,
} from "@/features/files/hooks";
import { useSoCDevices } from "@/features/soc-devices/hooks";
import {
  createInstallationSiteFormSchema,
  type CreateInstallationSiteFormValues,
  type InstallationSite,
} from "@/lib/schemas";

export function InstallationSitesView() {
  const [selectedSiteId, setSelectedSiteId] = useState<number | null>(null);
  const [editingSiteId, setEditingSiteId] = useState<number | null>(null);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const installationSitesQuery = useInstallationSites({
    search,
    skip: (page - 1) * pageSize,
    take: pageSize,
  });
  const siteQuery = useInstallationSite(selectedSiteId);
  const socDevicesQuery = useSoCDevices();
  const createSite = useCreateInstallationSite();
  const updateSite = useUpdateInstallationSite();
  const deleteSite = useDeleteInstallationSite();

  const activePairingSiteIds = useMemo(() => {
    const ids = new Set<number>();
    socDevicesQuery.data?.forEach((device) => {
      if (device.isConnected) {
        ids.add(device.installationSiteId);
      }
    });
    return ids;
  }, [socDevicesQuery.data]);

  const createForm = useForm<CreateInstallationSiteFormValues>({
    resolver: zodResolver(createInstallationSiteFormSchema),
    defaultValues: {
      name: "",
      latitude: 0,
      longitude: 0,
    },
  });

  const resetForm = () => {
    createForm.reset({
      name: "",
      latitude: 0,
      longitude: 0,
    });
  };

  const handleSubmit = (values: CreateInstallationSiteFormValues) => {
    if (editingSiteId !== null) {
      updateSite.mutate(
        { id: editingSiteId, payload: values },
        {
          onSuccess: () => {
            setEditingSiteId(null);
            resetForm();
          },
        },
      );
      return;
    }

    createSite.mutate(values, {
      onSuccess: (site) => {
        setSelectedSiteId(site.id);
        setPage(1);
        resetForm();
      },
    });
  };

  const handleStartEdit = (site: InstallationSite) => {
    setEditingSiteId(site.id);
    createForm.reset({
      name: site.name,
      latitude: site.latitude,
      longitude: site.longitude,
    });
  };

  const handleCancelEdit = () => {
    setEditingSiteId(null);
    resetForm();
  };

  const handleDelete = (id: number, name: string) => {
    if (!window.confirm(`Installationsort "${name}" wirklich löschen?`)) {
      return;
    }

    deleteSite.mutate(id, {
      onSuccess: () => {
        if (editingSiteId === id) {
          handleCancelEdit();
        }
        if (selectedSiteId === id) {
          setSelectedSiteId(null);
        }
      },
    });
  };

  const isEditing = editingSiteId !== null;
  const isSubmitting = createSite.isPending || updateSite.isPending;

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader title="Installationsorte" description="Konfiguration der Installationsorte">
        <div className="relative">
          <Search className="absolute left-2.5 top-2.5 h-4 w-4 text-muted-foreground" />
          <Input
            className="w-72 pl-8"
            placeholder="Nach Name suchen..."
            value={search}
            onChange={(event) => {
              setSearch(event.target.value);
              setPage(1);
            }}
          />
        </div>
      </PageHeader>

      <div className="space-y-6">
        <div className="grid gap-6 lg:grid-cols-[380px_minmax(0,1fr)]">
          <Card>
            <CardHeader>
              <CardTitle>
                {isEditing ? "Installationsort bearbeiten" : "Neuen Installationsort anlegen"}
              </CardTitle>
              <CardDescription>
                {isEditing
                  ? "Bearbeite Name, Breiten- und Längengrad des ausgewählten Installationsorts."
                  : "Lege einen neuen Installationsort an."}
              </CardDescription>
            </CardHeader>
            <CardContent>
              <form onSubmit={createForm.handleSubmit(handleSubmit)} className="space-y-4">
                <div className="space-y-2">
                  <Label htmlFor="site-name">Name</Label>
                  <Input
                    id="site-name"
                    {...createForm.register("name")}
                    placeholder="Dach Südseite"
                  />
                  {createForm.formState.errors.name && (
                    <p className="text-xs text-destructive">
                      {createForm.formState.errors.name.message}
                    </p>
                  )}
                </div>

                <div className="space-y-2">
                  <Label htmlFor="site-latitude">Breitengrad</Label>
                  <Input
                    id="site-latitude"
                    type="number"
                    step="0.000001"
                    {...createForm.register("latitude")}
                  />
                  {createForm.formState.errors.latitude && (
                    <p className="text-xs text-destructive">
                      {createForm.formState.errors.latitude.message}
                    </p>
                  )}
                </div>

                <div className="space-y-2">
                  <Label htmlFor="site-longitude">Längengrad</Label>
                  <Input
                    id="site-longitude"
                    type="number"
                    step="0.000001"
                    {...createForm.register("longitude")}
                  />
                  {createForm.formState.errors.longitude && (
                    <p className="text-xs text-destructive">
                      {createForm.formState.errors.longitude.message}
                    </p>
                  )}
                </div>

                <div className="flex gap-2">
                  <Button type="submit" className="flex-1" disabled={isSubmitting}>
                    {isEditing
                      ? updateSite.isPending
                        ? "Wird gespeichert..."
                        : "Änderungen speichern"
                      : createSite.isPending
                        ? "Wird angelegt..."
                        : "Installationsort anlegen"}
                  </Button>
                  {isEditing && (
                    <Button
                      type="button"
                      variant="outline"
                      onClick={handleCancelEdit}
                      disabled={updateSite.isPending}
                    >
                      Abbrechen
                    </Button>
                  )}
                </div>
              </form>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>Installationsorte</CardTitle>
              <CardDescription>Alle vorhandenen Installationsorte im Überblick.</CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              {installationSitesQuery.isLoading ? (
                <LoadingSpinner />
              ) : installationSitesQuery.isError ? (
                <ErrorState
                  message={installationSitesQuery.error.message}
                  onRetry={() => {
                    void installationSitesQuery.refetch();
                  }}
                />
              ) : installationSitesQuery.data && installationSitesQuery.data.length > 0 ? (
                <>
                  <div className="overflow-hidden rounded-md border">
                    <table className="w-full text-sm">
                      <thead>
                        <tr className="border-b bg-muted/50">
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Name
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Koordinaten
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Panels
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Pairing
                          </th>
                          <th className="px-4 py-3 text-right font-medium text-muted-foreground">
                            Aktionen
                          </th>
                        </tr>
                      </thead>
                      <tbody>
                        {installationSitesQuery.data.map((site) => (
                          <tr
                            key={site.id}
                            className={`border-b last:border-0 cursor-pointer transition-colors ${
                              selectedSiteId === site.id ? "bg-muted" : "hover:bg-muted/40"
                            }`}
                            onClick={() => setSelectedSiteId(site.id)}
                          >
                            <td className="px-4 py-3">
                              <div>
                                <p className="font-medium">{site.name}</p>
                                <p className="text-xs text-muted-foreground">ID {site.id}</p>
                              </div>
                            </td>
                            <td className="px-4 py-3 text-muted-foreground">
                              {site.latitude}, {site.longitude}
                            </td>
                            <td className="px-4 py-3 text-muted-foreground">
                              {site.solarPanels.length}
                            </td>
                            <td className="px-4 py-3">
                              {activePairingSiteIds.has(site.id) ? (
                                <Badge variant="success">Aktiv</Badge>
                              ) : (
                                <Badge variant="outline">Keine</Badge>
                              )}
                            </td>
                            <td className="px-4 py-3 text-right">
                              <div className="flex justify-end gap-2">
                                <Button
                                  type="button"
                                  variant="outline"
                                  size="sm"
                                  disabled={updateSite.isPending}
                                  onClick={(event) => {
                                    event.stopPropagation();
                                    handleStartEdit(site);
                                  }}
                                >
                                  Bearbeiten
                                </Button>
                                <Button
                                  type="button"
                                  variant="destructive"
                                  size="sm"
                                  disabled={deleteSite.isPending}
                                  onClick={(event) => {
                                    event.stopPropagation();
                                    handleDelete(site.id, site.name);
                                  }}
                                >
                                  Löschen
                                </Button>
                              </div>
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>

                  <div className="flex items-center justify-between text-sm text-muted-foreground">
                    <span>
                      Seite {page}
                      {search ? ` - Filter: "${search}"` : ""}
                    </span>
                    <div className="flex gap-2">
                      <Button
                        variant="outline"
                        size="sm"
                        disabled={page === 1}
                        onClick={() => setPage((current) => current - 1)}
                      >
                        Zurück
                      </Button>
                      <Button
                        variant="outline"
                        size="sm"
                        disabled={installationSitesQuery.data.length < pageSize}
                        onClick={() => setPage((current) => current + 1)}
                      >
                        Weiter
                      </Button>
                    </div>
                  </div>
                </>
              ) : (
                <EmptyState message="Keine Installationsorte gefunden." />
              )}
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader className="flex flex-row items-start justify-between space-y-0">
            <div className="space-y-1.5">
              <CardTitle>Ausgewählter Installationsort</CardTitle>
              <CardDescription>Details und zugeordnete Solarpanels.</CardDescription>
            </div>
          </CardHeader>
          <CardContent className="space-y-4">
            {selectedSiteId === null ? (
              <EmptyState message="Noch kein Installationsort ausgewählt." />
            ) : siteQuery.isLoading ? (
              <LoadingSpinner />
            ) : siteQuery.isError ? (
              <ErrorState
                message={siteQuery.error.message}
                onRetry={() => {
                  void siteQuery.refetch();
                }}
              />
            ) : siteQuery.data ? (
              <>
                <div className="grid gap-4 md:grid-cols-3">
                  <div className="rounded-md border p-4">
                    <p className="text-sm text-muted-foreground">Name</p>
                    <p className="mt-1 font-semibold">{siteQuery.data.name}</p>
                  </div>
                  <div className="rounded-md border p-4">
                    <p className="text-sm text-muted-foreground">Breitengrad</p>
                    <p className="mt-1 font-semibold">{siteQuery.data.latitude}</p>
                  </div>
                  <div className="rounded-md border p-4">
                    <p className="text-sm text-muted-foreground">Längengrad</p>
                    <p className="mt-1 font-semibold">{siteQuery.data.longitude}</p>
                  </div>
                </div>

                <div className="space-y-3">
                  <div>
                    <h3 className="font-semibold">Solarpanels</h3>
                    <p className="text-sm text-muted-foreground">
                      {siteQuery.data.solarPanels.length} verknüpfte Panels
                    </p>
                  </div>

                  {siteQuery.data.solarPanels.length > 0 ? (
                    <div className="space-y-3">
                      {siteQuery.data.solarPanels.map((panel) => (
                        <div key={panel.id} className="rounded-md border p-4">
                          <div className="flex flex-wrap items-center justify-between gap-4">
                            <div>
                              <p className="font-medium">Panel #{panel.id}</p>
                              <p className="text-sm text-muted-foreground">
                                Seriennummer: {panel.serialNumber || "nicht gesetzt"}
                              </p>
                            </div>
                            <div className="flex flex-wrap items-center gap-4">
                              <div className="space-y-0.5 text-sm text-muted-foreground">
                                <p>{panel.linearMotors.length} Linearmotor(en)</p>
                                <p>
                                  {panel.tiltMeasuringUnit ? 1 : 0} Neigungssensor(en)
                                </p>
                                <p>
                                  {panel.currentMeasuringUnit ? 1 : 0} Stromsensor(en)
                                </p>
                              </div>
                              <Button asChild variant="outline" size="sm">
                                <Link href={`/solar-panels?panelId=${panel.id}`}>
                                  Im Solarpanel-Bereich öffnen
                                  <ArrowRight className="ml-2 h-4 w-4" />
                                </Link>
                              </Button>
                            </div>
                          </div>
                        </div>
                      ))}
                    </div>
                  ) : (
                    <div className="space-y-3">
                      <EmptyState message="Diesem Installationsort sind noch keine Panels zugeordnet." />
                      <div className="flex justify-center">
                        <Button asChild>
                          <Link
                            href={`/solar-panels?installationSiteId=${siteQuery.data.id}`}
                          >
                            <Plus className="mr-2 h-4 w-4" />
                            Solarpanel für diesen Installationsort anlegen
                          </Link>
                        </Button>
                      </div>
                    </div>
                  )}
                </div>
              </>
            ) : (
              <EmptyState message="Kein Installationsort gefunden." />
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  );
}
