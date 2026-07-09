using System.Collections.ObjectModel;

namespace FinancialOrganizer.Core.Models;

public class ProductCategoryModel : BaseModel
{
    private readonly ObservableCollection<ProductTypeModel> _productTypes = [];

    public string Name { get; init; } = string.Empty;

    public List<ProductTypeModel> ProductTypes
    {
        init => _productTypes = new(value);
    }

    public ObservableCollection<ProductTypeModel> ObservableProductTypes
    {
        get => _productTypes;
    }

    public override string ToString() => Name;
}