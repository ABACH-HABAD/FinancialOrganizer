namespace FinancialOrganizer.Core.Models;

public class ProductTypeModel : BaseModel
{
    public string Name { get; init; } = string.Empty;
    public ProductCategoryModel? Category { get; set; } = null;

    public override string ToString() => Name;
}