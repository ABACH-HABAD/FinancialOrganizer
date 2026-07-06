namespace FinancialOrganizer.Database.Data.Entities;

internal class ConsumptionEntity : BaseTransactionEntity
{
    public double Count { get; set; }

    public int ProductId { get; set; }

    public virtual ProductEntity Product { get; set; } = null!;
}