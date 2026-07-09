using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryConsumptionSelectorExtencions
{
    public static IQueryable<ConsumptionModel> ToConsumptionModel(this IQueryable<ConsumptionEntity> query)
    {
        return query.Select(ConsumptionSelector.ToConsumptionModel);
    }
}