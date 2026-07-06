namespace FinancialOrganizer.Core.Models;

public class StoreModel : BaseModel
{
    private string? _address;
    public string? Address
    {
        get
        {
            if (_address == string.Empty) return null;
            else return _address;
        }

        init
        {
            if (value == string.Empty) _address = null;
            else _address = value;
        }
    }

    public OrganizationModel? Organization { get; init; } = null!;
    public RegionModel? Region { get; init; }

    public string FullAddress => $"{(Region == null ? string.Empty : ($"{Region.Name}"))}{(Address == null || Address == string.Empty ? string.Empty : ($", {Address}"))}";

    public override string ToString()
    {
        if (Organization != null) return $"{Organization.Name} ({FullAddress})";
        else return Address ?? "Такого магазина не существует";
    }
}