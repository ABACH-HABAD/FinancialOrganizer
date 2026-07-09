namespace FinancialOrganizer.Core.Models;

public class IncomeModel : BaseTransactionModel
{
    public IncomeSourceModel IncomeSource { get; init; } = null!;

    public override string DisplayName => IncomeSource.ToString();

    public override bool IsGood => true;
    public override string DisplayType => "доход";
}