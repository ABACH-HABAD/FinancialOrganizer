namespace FinancialOrganizer.Database.Data.Entities;

internal class IncomeEntity : BaseTransactionEntity
{
    public int IncomeSourceId { get; set; }

    public virtual IncomeSourceEntity IncomeSource { get; set; } = null!;
}