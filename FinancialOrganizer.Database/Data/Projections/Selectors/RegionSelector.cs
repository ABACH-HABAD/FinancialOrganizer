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
        Name = region.Name,
        Stores = region.Stores
        .Select
        (
            store => new StoreModel
            {
                Id = store.Id,
                Address = store.Address,
                Organization = new OrganizationModel
                {
                    Id = store.Organization.Id,
                    Name = store.Organization.Name,
                    Description = store.Organization.Description,
                },
                Region = new RegionModel
                {
                    Id = store.Region.Id,
                    Name = store.Region.Name,
                }
            }
        ).ToList()
    };
}