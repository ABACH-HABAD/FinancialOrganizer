namespace FinancialOrganizer.Database.Data.Entities;

internal abstract class BaseTransactionEntity : BaseEntity
{
    public DateTime Time { get; set; }
    public double Price { get; set; }

    public int PaymentTypeId { get; set; }

    public virtual PaymentTypeEntity PaymentType { get; set; } = null!;
}