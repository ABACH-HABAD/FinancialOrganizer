namespace FinancialOrganizer.Database.Data.Entities;

internal class ConsumptionEntity : BaseTransactionEntity
{
    public double Count { get; set; }

    public int ProductId { get; set; }
    public int ConsumptionTypeId { get; set; }

    public virtual ProductEntity Product { get; set; } = null!;
    public virtual ConsumptionTypeEntity ConsumptionType { get; set; } = null!;
}