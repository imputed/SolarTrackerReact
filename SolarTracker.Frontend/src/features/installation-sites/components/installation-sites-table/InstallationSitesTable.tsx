"use client";

import { Plus } from "lucide-react";
import { LoadingSpinner, ErrorState, EmptyState } from "@/components/shared/states/States";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader } from "@/components/ui/card";
import { hasConfiguredPairing } from "@/features/installation-sites/functions/has-configured-pairing";
import type { InstallationSitesTableProps } from "@/types/installation-sites/installation-sites-table-props";

export function InstallationSitesTable({
  installationSitesQuery,
  page,
  pageSize,
  search,
  setPage,
  selectedSiteId,
  activePairingSiteIds,
  onSelectSite,
  onStartEdit,
  onDelete,
  onOpenCreate,
  updateSitePending,
  deleteSitePending,
}: InstallationSitesTableProps) {
  return (
    <Card>
      <CardHeader />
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
                            Pairing Active
                          </th>
                          <th className="px-4 py-3 text-left font-medium text-muted-foreground">
                            Pairing Configured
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
                            onClick={() => {
                              onSelectSite(site.id);
                            }}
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
                            <td className="px-4 py-3">
                              {hasConfiguredPairing(site) ? (
                                <Badge variant="success">Konfiguriert</Badge>
                              ) : (
                                <Badge variant="outline">Nicht konfiguriert</Badge>
                              )}
                            </td>
                            <td className="px-4 py-3 text-right">
                              <div className="flex justify-end gap-2">
                                <Button
                                  type="button"
                                  variant="outline"
                                  size="sm"
                                  disabled={updateSitePending}
                                  onClick={(event) => {
                                    event.stopPropagation();
                                    onStartEdit(site);
                                  }}
                                >
                                  Bearbeiten
                                </Button>
                                <Button
                                  type="button"
                                  variant="destructive"
                                  size="sm"
                                  disabled={deleteSitePending}
                                  onClick={(event) => {
                                    event.stopPropagation();
                                    onDelete(site.id, site.name);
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
              <div className="flex justify-end">
                <Button type="button" onClick={onOpenCreate}>
                  <Plus className="mr-2 h-4 w-4" />
                  Neuen Installationsort anlegen
                </Button>
              </div>
      </CardContent>
    </Card>
  );
}