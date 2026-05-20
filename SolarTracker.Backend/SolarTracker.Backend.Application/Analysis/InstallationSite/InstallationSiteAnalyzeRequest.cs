using SolarTracker.Application.Enums;

namespace SolarTracker.Application.Analysis.InstallationSite;

public sealed record InstallationSiteAnalyzeRequest(
    InstallationSiteAnalysisNode? Filter,
    InstallationSiteAnalyzeField? SortBy,
    bool SortDescending = false,
    int Skip = 0,
    int Take = 50);
