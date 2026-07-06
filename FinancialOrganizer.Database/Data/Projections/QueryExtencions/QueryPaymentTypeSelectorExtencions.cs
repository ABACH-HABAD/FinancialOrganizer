using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.Selectors;

namespace FinancialOrganizer.Database.Data.Projections.QueryExtencions;

internal static class QueryPaymentTypeSelectorExtencions
{
    public static IQueryable<PaymentTypeModel> ToPaymentTypeModel(this IQueryable<PaymentTypeEntity> query)
    {
        return query.Select(PaymentTypeSelector.ToPaymentTypeModel);
    }
}