namespace FinancialOrganizer.Database.Data.Entities;

internal class PaymentTypeEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public virtual List<IncomeEntity> Incomes { get; set; } = [];
    public virtual List<ConsumptionEntity> Consumptions { get; set; } = [];
}