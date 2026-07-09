using System.Collections.ObjectModel;

namespace FinancialOrganizer.Core.Models;

public class RegionModel : BaseModel
{
    public string Name { get; init; } = string.Empty;

    private List<StoreModel> _stores = [];

    public List<StoreModel> Stores { init => _stores = value; }
    public ObservableCollection<StoreModel> ObservableStores => new(_stores);

    public override string ToString() => Name;
}