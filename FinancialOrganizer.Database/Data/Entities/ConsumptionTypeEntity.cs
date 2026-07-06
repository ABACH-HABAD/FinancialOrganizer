namespace FinancialOrganizer.Database.Data.Entities;

internal class ConsumptionTypeEntity : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public List<ConsumptionEntity> Consumptions { get; set; } = [];
}