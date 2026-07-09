using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryProductSelectorExtencions
{
    public static IQueryable<ProductModel> ToProductModel(this IQueryable<ProductEntity> query)
    {
        return query.Select(ProductSelector.ToProductModel);
    }
}