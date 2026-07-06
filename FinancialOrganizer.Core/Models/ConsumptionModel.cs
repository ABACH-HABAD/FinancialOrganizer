namespace FinancialOrganizer.Core.Models;

internal class ConsumptionModel : BaseTransactionModel
{
    public double Count { get; init; }

    public ProductModel Product { get; init; } = null!;
    public ConsumptionTypeModel ConsumptionType { get; init; } = null!;
}