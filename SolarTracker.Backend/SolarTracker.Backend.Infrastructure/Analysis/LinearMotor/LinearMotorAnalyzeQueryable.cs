using SolarTracker.Application.Analysis.LinearMotor;
using SolarTracker.Infrastructure.Persistence.Entities;

using SolarTracker.Application.Enums;
namespace SolarTracker.Infrastructure.Analysis.LinearMotor;

internal static class LinearMotorAnalyzeQueryable
{
    internal static IQueryable<LinearMotorDb> ApplyAnalyze(
        this IQueryable<LinearMotorDb> query,
        LinearMotorAnalyzeRequest request)
    {
        query = query.Where(LinearMotorAnalyzeExpressionBuilder.BuildPredicate(request.Filter));
        query = ApplySort(query, request.SortBy ?? LinearMotorAnalyzeField.Id, request.SortDescending);
        query = query.Skip(request.Skip).Take(request.Take);

        return query;
    }

    private static IQueryable<LinearMotorDb> ApplySort(
        IQueryable<LinearMotorDb> query,
        LinearMotorAnalyzeField sortBy,
        bool descending) =>
        sortBy switch
        {
            LinearMotorAnalyzeField.Id => descending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id),
            LinearMotorAnalyzeField.SolarPanelId =>
                descending
                    ? query.OrderByDescending(x => x.SolarPanelId).ThenBy(x => x.Id)
                    : query.OrderBy(x => x.SolarPanelId).ThenBy(x => x.Id),
            LinearMotorAnalyzeField.Name =>
                descending
                    ? query.OrderByDescending(x => x.Name).ThenBy(x => x.Id)
                    : query.OrderBy(x => x.Name).ThenBy(x => x.Id),
            _ =>
                descending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id),
        };
}
