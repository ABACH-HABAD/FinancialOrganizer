namespace FinancialOrganizer.Database.Data.Entities;

internal class ProductEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int ProductTypeId { get; set; }
    public int StoreId { get; set; }

    public virtual ProductTypeEntity ProductType { get; set; } = null!;
    public virtual StoreEntity Store { get; set; } = null!;
    public virtual ConsumptionEntity Consumption { get; set; } = null!;
}