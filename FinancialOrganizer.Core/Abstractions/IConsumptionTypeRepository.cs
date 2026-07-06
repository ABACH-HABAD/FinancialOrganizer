using FinancialOrganizer.Core.Models;
namespace FinancialOrganizer.Core.Abstractions;

public interface IConsumptionTypeRepository
{
    public Task<ConsumptionTypeModel?> GetByIdAsync(int consumptionTypeId, CancellationToken cancellationToken = default);
    public Task<ConsumptionTypeModel?> GetByNameAsync(string consumptionTypeName, CancellationToken cancellationToken = default);
    public Task<List<ConsumptionTypeModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddConsumptionTypeAsync(string consumptionTypeName, CancellationToken cancellationToken = default);
    public Task AddConsumptionTypeAsync(ConsumptionTypeModel consumptionType, CancellationToken cancellationToken = default);

    public Task UpdateConsumptionTypeAsync(ConsumptionTypeModel consumptionType, CancellationToken cancellationToken = default);

    public Task DeleteConsumptionTypeAsync(int consumptionTypeId, CancellationToken cancellationToken = default);
}