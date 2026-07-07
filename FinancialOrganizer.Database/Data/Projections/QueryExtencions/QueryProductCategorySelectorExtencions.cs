using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryProductCategorySelectorExtencions
{
    public static IQueryable<ProductCategoryModel> ToProductCategoryModel(this IQueryable<ProductCategoryEntity> query)
    {
        return query.Select(Selectors.ProductCategorySelector.ToProductCategoryModel);
    }
}