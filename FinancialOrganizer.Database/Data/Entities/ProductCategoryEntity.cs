namespace FinancialOrganizer.Database.Data.Entities;

internal class ProductCategoryEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public virtual List<ProductTypeEntity> ProductTypes { get; set; } = [];
}