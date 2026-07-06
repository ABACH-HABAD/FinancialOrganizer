using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class OrganizationSelector
{
    public static Expression<Func<OrganizationEntity, OrganizationModel>> ToOrganizationModel = organization =>
    new OrganizationModel
    {
        Id = organization.Id,
        Name = organization.Name,
        Description = organization.Description
    };
}