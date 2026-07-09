namespace FinancialOrganizer.Core.Models;

public class ConsumptionModel : BaseTransactionModel
{
    public double Count { get; init; }

    public ProductModel Product { get; init; } = null!;
    public ConsumptionTypeModel ConsumptionType { get; init; } = null!;

    public override bool IsGood => false;
    public override string DisplayType => "расход";
    public override string DisplayName => $"{ConsumptionType}: {Count} * {Product}";
    public override double DisplayPrice => Price * Count;
}