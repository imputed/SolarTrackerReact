using SolarTracker.Application.Analysis.InstrumentationSamples;
using SolarTracker.Infrastructure.Persistence.Entities;

using SolarTracker.Application.Enums;
namespace SolarTracker.Infrastructure.Analysis.InstrumentationSamples;

internal static class InstrumentationSampleAnalyzeQueryable
{
    internal static IQueryable<PanelInstrumentationSampleDb> ApplyAnalyze(
        this IQueryable<PanelInstrumentationSampleDb> query,
        InstrumentationSampleAnalyzeRequest request)
    {
        query = query.Where(InstrumentationSampleAnalyzeExpressionBuilder.BuildPredicate(request.Filter));
        query = ApplySort(query, request.SortBy ?? InstrumentationSampleAnalyzeField.Id, request.SortDescending);
        query = query.Skip(request.Skip).Take(request.Take);

        return query;
    }

    private static IQueryable<PanelInstrumentationSampleDb> ApplySort(
        IQueryable<PanelInstrumentationSampleDb> query,
        InstrumentationSampleAnalyzeField sortBy,
        bool descending) =>
        sortBy switch
        {
            InstrumentationSampleAnalyzeField.Id =>
                descending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id),
            InstrumentationSampleAnalyzeField.SolarPanelId =>
                descending
                    ? query.OrderByDescending(x => x.SolarPanelId).ThenByDescending(x => x.Id)
                    : query.OrderBy(x => x.SolarPanelId).ThenBy(x => x.Id),
            InstrumentationSampleAnalyzeField.TiltDegrees =>
                descending
                    ? query.OrderByDescending(x => x.TiltDegrees).ThenByDescending(x => x.Id)
                    : query.OrderBy(x => x.TiltDegrees).ThenBy(x => x.Id),
            InstrumentationSampleAnalyzeField.CurrentMilliamps =>
                descending
                    ? query.OrderByDescending(x => x.CurrentMilliamps).ThenByDescending(x => x.Id)
                    : query.OrderBy(x => x.CurrentMilliamps).ThenBy(x => x.Id),
            InstrumentationSampleAnalyzeField.RecordedAtUtc =>
                descending
                    ? query.OrderByDescending(x => x.RecordedAtUtc).ThenByDescending(x => x.Id)
                    : query.OrderBy(x => x.RecordedAtUtc).ThenBy(x => x.Id),
            _ =>
                descending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id),
        };
}
