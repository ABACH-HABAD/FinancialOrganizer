namespace FinancialOrganizer.Core.Models;

public class PaymentTypeModel : BaseModel
{
    public string Name { get; init; } = string.Empty;

    public override string ToString() => Name;
}