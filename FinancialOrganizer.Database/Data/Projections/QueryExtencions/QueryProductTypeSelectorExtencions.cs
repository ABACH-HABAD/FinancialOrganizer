using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryProductTypeSelectorExtencions
{
    public static IQueryable<ProductTypeModel> ToProdcutModels(this IQueryable<ProductTypeEntity> query)
    {
        return query.Select(ProductTypeSelector.ToProductTypeModel);
    }
}