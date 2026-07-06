using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryStoreSelectorExtencions
{
    public static IQueryable<StoreModel> ToStoreModel(this IQueryable<StoreEntity> query)
    {
        return query.Select(StoreSelector.ToStoreModel);
    }
}