using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IConsumptionRepository
{
    public Task<ConsumptionModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<List<ConsumptionModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddConsumptionAsync(ConsumptionModel consumption, CancellationToken cancellationToken = default);
    public Task UpdateConsumptionAsync(ConsumptionModel consumption, CancellationToken cancellationToken = default);
    public Task DeleteConsumptionAsync(int id, CancellationToken cancellationToken = default);
}