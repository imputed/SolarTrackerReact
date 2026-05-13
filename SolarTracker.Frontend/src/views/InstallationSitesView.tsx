"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { Search } from "lucide-react";
import { PageHeader } from "@/components/shared/PageHeader";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/States";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import {
  useCreateInstallationSite,
  useInstallationSite,
  useInstallationSites,
} from "@/features/files/hooks";
import {
  createInstallationSiteFormSchema,
  type CreateInstallationSiteFormValues,
} from "@/lib/schemas";

export function InstallationSitesView() {
  const [selectedSiteId, setSelectedSiteId] = useState<number | null>(null);
  const [search, setSearch] = useState("");
  const [page, setPage] = useState(1);
  const pageSize = 10;

  const installationSitesQuery = useInstallationSites({
    search,
    skip: (page - 1) * pageSize,
    take: pageSize,
  });
  const siteQuery = useInstallationSite(selectedSiteId);
  const createSite = useCreateInstallationSite();

  const createForm = useForm<CreateInstallationSiteFormValues>({
    resolver: zodResolver(createInstallationSiteFormSchema),
    defaultValues: {
      name: "",
      latitude: 0,
      longitude: 0,
    },
  });

  const handleCreate = (values: CreateInstallationSiteFormValues) => {
    createSite.mutate(values, {
      onSuccess: (site) => {
        setSelectedSiteId(site.id);
        setPage(1);
        createForm.reset({
          name: "",
          latitude: 0,
          longitude: 0,
        });
      },
    });
  };

  return (
    <div className="space-y-6 animate-fade-in">
      <PageHeader
        title="Installationsorte"
        description="Konfiguration der Installationsorte"
      >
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

      <div className="grid gap-6 lg:grid-cols-[380px_minmax(0,1fr)]">
        <Card>
          <CardHeader>
            <CardTitle>Neuen Installationsort anlegen</CardTitle>
            <CardDescription>Lege einen neuen Installationsort an.</CardDescription>
          </CardHeader>
          <CardContent>
            <form onSubmit={createForm.handleSubmit(handleCreate)} className="space-y-4">
              <div className="space-y-2">
                <Label htmlFor="site-name">Name</Label>
                <Input id="site-name" {...createForm.register("name")} placeholder="Dach Südseite" />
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

              <Button type="submit" className="w-full" disabled={createSite.isPending}>
                {createSite.isPending ? "Wird angelegt..." : "Installationsort anlegen"}
              </Button>
            </form>
          </CardContent>
        </Card>

        <div className="space-y-6">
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
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Name</th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Koordinaten</th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">Panels</th>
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
                            <td className="px-4 py-3 text-muted-foreground">{site.solarPanels.length}</td>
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
                            <div className="flex items-center justify-between gap-4">
                              <div>
                                <p className="font-medium">Panel #{panel.id}</p>
                                <p className="text-sm text-muted-foreground">
                                  Seriennummer: {panel.serialNumber || "nicht gesetzt"}
                                </p>
                              </div>
                              <p className="text-sm text-muted-foreground">
                                {panel.linearMotors.length} Linearmotor(en)
                              </p>
                            </div>
                          </div>
                        ))}
                      </div>
                    ) : (
                      <EmptyState message="Diesem Installationsort sind noch keine Panels zugeordnet." />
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
    </div>
  );
}
