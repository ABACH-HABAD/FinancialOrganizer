namespace FinancialOrganizer.Database.Data.Entities;

internal class ProductTypeEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int ProdcutCategoryId { get; set; }

    public virtual ProductCategoryEntity ProdcutCategory { get; set; } = null!;
    public virtual List<ProductEntity> Products { get; set; } = [];
}