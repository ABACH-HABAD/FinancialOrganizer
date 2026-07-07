using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal class IncomeSourceSelector
{
    public static Expression<Func<IncomeSourceEntity, IncomeSourceModel>> ToIncomeSourceModel = source =>
    new IncomeSourceModel
    {
        Id = source.Id,
        Description = source.Description,
        Organization = new OrganizationModel
        {
            Id = source.Organization.Id,
            Name = source.Organization.Name,
        }
    };
}