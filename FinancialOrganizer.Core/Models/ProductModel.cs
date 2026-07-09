namespace FinancialOrganizer.Core.Models;

public class ProductModel : BaseModel
{
    public ProductTypeModel ProductType { get; init; } = null!;
    public StoreModel Store { get; init; } = null!;

    public override string ToString() => ProductType.ToString();
}