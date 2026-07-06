using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class ConsumptionTypeSelector
{
    public static Expression<Func<ConsumptionTypeEntity, ConsumptionTypeModel>> ToConsumptionTypeModel = type =>
    new ConsumptionTypeModel
    {
        Id = type.Id,
        Name = type.Name,
    };
}