namespace FinancialOrganizer.Core.Models;

public abstract class BaseTransactionModel : BaseModel
{
    public DateTime Time { get; set; }
    public double Price { get; init; }

    public PaymentTypeModel PaymentType { get; init; } = null!;
}