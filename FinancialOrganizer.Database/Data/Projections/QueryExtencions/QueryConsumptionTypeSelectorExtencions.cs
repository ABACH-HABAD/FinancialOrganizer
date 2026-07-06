using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryConsumptionTypeSelectorExtencions
{
    public static IQueryable<ConsumptionTypeModel> ToConsumptionTypeModels(this IQueryable<ConsumptionTypeEntity> query)
    {
        return query.Select(ConsumptionTypeSelector.ToConsumptionTypeModel);
    }
}