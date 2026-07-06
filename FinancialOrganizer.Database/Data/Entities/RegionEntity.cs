namespace FinancialOrganizer.Database.Data.Entities;

internal class RegionEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public virtual List<StoreEntity> Stores { get; set; } = [];
}