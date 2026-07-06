namespace FinancialOrganizer.Core.Models;

public class ProductModel : BaseModel
{
    public string Name { get; init; } = string.Empty;

    public ProductTypeModel? ProductType { get; init; } = null!;
    public StoreModel? Store { get; init; } = null!;
}