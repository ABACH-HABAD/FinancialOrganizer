namespace FinancialOrganizer.Core.Models;

public class OrganizationModel : BaseModel
{
    private string? _description;

    public string Name { get; init; } = string.Empty;
    public string? Description
    {
        get => _description;
        init
        {
            if (value == string.Empty || value == null) _description = null;
            else _description = value;
        }
    }

    public override string ToString() => $"{Name}{(Description != null || Description == string.Empty ? ($" ({Description})") : string.Empty)}";
}