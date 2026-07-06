using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class RegionSelector
{
    public static Expression<Func<RegionEntity, RegionModel>> ToRegionModel = region =>
    new RegionModel
    {
        Id = region.Id,
        Name = region.Name
    };
}