namespace FinancialOrganizer.Core.Models;

public abstract class BaseTransactionModel : BaseModel
{
    public DateTime Time { get; set; }
    public double Price { get; init; }

    public PaymentTypeModel PaymentType { get; init; } = null!;

    public abstract bool IsGood { get; }
    public string DisplayIsGood => IsGood ? string.Empty : "-";
    public abstract string DisplayType { get; }
    public abstract string DisplayName { get; }
    public virtual double DisplayPrice => Price;

    public override string ToString() => DisplayName;
}