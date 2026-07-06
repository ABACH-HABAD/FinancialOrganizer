namespace FinancialOrganizer.Database.Data.Entities;

internal class StoreEntity : BaseEntity
{
    public string? Address { get; set; }

    public int OrganizationId { get; set; }
    public int RegionId { get; set; }

    public virtual OrganizationEntity Organization { get; set; } = null!;
    public virtual RegionEntity Region { get; set; } = null!;
    public virtual List<ProductEntity> Products { get; set; } = [];
}