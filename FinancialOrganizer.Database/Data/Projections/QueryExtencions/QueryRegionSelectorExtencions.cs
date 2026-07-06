using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryRegionSelectorExtencions
{
    public static IQueryable<RegionModel> ToRegionModel(this IQueryable<RegionEntity> query)
    {
        return query.Select(RegionSelector.ToRegionModel);
    }
}