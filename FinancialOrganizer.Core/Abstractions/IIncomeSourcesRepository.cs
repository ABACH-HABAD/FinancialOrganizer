using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IIncomeSourcesRepository
{
    public Task<IncomeSourceModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<List<IncomeSourceModel>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task AddIncomeSourceAsync(IncomeSourceModel incomeSourceModel, CancellationToken cancellationToken = default);
    public Task UpdateIncomeSourceAsync(IncomeSourceModel incomeSourceModel, CancellationToken cancellationToken = default);
    public Task DeleteIncomeSourceAsync(int id, CancellationToken cancellationToken = default);
}