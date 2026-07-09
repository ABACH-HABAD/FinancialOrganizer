using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal class IncomeSelector
{
    public static Expression<Func<IncomeEntity, IncomeModel>> ToIncomeModel = income =>
    new IncomeModel
    {
        Id = income.Id,
        Price = income.Price,
        Time = income.Time,
        PaymentType = new PaymentTypeModel()
        {
            Id = income.PaymentType.Id,
            Name = income.PaymentType.Name,
        },
        IncomeSource = new IncomeSourceModel
        {
            Id = income.IncomeSource.Id,
            Description = income.IncomeSource.Description,
            Organization = new OrganizationModel
            {
                Id = income.IncomeSource.Organization.Id,
                Name = income.IncomeSource.Organization.Name,
                Description = income.IncomeSource.Description
            },
        }
    };
}