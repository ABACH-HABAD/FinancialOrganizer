namespace FinancialOrganizer.Core.Models;

public class RegionModel : BaseModel
{
    public string Name { get; init; } = string.Empty;

    public override string ToString() => Name;
}