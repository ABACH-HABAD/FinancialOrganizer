using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryIncomeSelectorExtencions
{
    public static IQueryable<IncomeModel> ToIncomeModel(this IQueryable<IncomeEntity> query)
    {
        return query.Select(IncomeSelector.ToIncomeModel);
    }
}