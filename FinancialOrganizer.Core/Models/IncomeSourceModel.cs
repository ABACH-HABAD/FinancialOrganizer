namespace FinancialOrganizer.Core.Models;

public class IncomeSourceModel : BaseModel
{
    public string Description { get; init; } = string.Empty;
    public OrganizationModel Organization { get; init; } = null!;

    public string FullName => $"{Description} ({Organization.Name})";

    public override string ToString() => FullName;
}