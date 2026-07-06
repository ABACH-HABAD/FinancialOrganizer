namespace FinancialOrganizer.Core.Models;

public class IncomeModel : BaseTransactionModel
{
    public IncomeSourceModel IncomeSource { get; init; } = null!;
}