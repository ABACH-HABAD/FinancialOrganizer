namespace FinancialOrganizer.Database.Data.Entities;

internal class IncomeSourceEntity : BaseEntity
{
    public string Description { get; set; } = string.Empty;

    public int OrganizationId { get; set; }

    public virtual OrganizationEntity Organization { get; set; } = null!;
    public virtual List<IncomeEntity> Incomes { get; set; } = [];
}