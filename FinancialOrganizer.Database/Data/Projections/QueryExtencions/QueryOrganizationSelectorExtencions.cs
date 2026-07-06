using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryOrganizationSelectorExtencions
{
    public static IQueryable<OrganizationModel> ToOrganizationModel(this IQueryable<OrganizationEntity> query)
    {
        return query.Select(OrganizationSelector.ToOrganizationModel);
    }
}