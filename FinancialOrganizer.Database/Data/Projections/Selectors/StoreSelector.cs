using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class StoreSelector
{
    public static Expression<Func<StoreEntity, StoreModel>> ToStoreModel = store =>
    new StoreModel
    {
        Id = store.Id,
        Address = store.Address,
        Organization = store.Organization != null ?
        new OrganizationModel
        {
            Id = store.Organization.Id,
            Name = store.Organization.Name
        } : null,
        Region = store.Region != null ?
        new RegionModel
        {
            Id = store.Region.Id,
            Name = store.Region.Name
        } : null
    };
}