using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryIncomeSourceSelectorExtencions
{
    public static IQueryable<IncomeSourceModel> ToIncomeSourceModel(this IQueryable<IncomeSourceEntity> query)
    {
        return query.Select(IncomeSourceSelector.ToIncomeSourceModel);
    }
}