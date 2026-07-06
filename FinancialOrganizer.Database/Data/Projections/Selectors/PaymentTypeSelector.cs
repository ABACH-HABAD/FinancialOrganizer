using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class PaymentTypeSelector
{
    public static Expression<Func<PaymentTypeEntity, PaymentTypeModel>> ToPaymentTypeModel = type =>
        new PaymentTypeModel
        {
            Id = type.Id,
            Name = type.Name,
        };
}