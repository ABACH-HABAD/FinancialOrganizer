namespace FinancialOrganizer.Database.Data.Entities;

internal class OrganizationEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public virtual List<StoreEntity> Stores { get; set; } = [];
    public virtual List<IncomeSourceEntity> IncomeSources { get; set; } = [];
}