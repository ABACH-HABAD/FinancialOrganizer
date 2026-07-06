using System.Collections.ObjectModel;

namespace FinancialOrganizer.Core.Models;

public class ProductCategoryModel : BaseModel
{
    public string Name { get; init; } = string.Empty;

    public List<ProductTypeModel> ProductTypes { get; init; } = [];
}