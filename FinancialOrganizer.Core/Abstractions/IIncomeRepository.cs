using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IIncomeRepository
{
    public Task<List<IncomeModel>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<IncomeModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task AddIncomeAsync(IncomeModel income, CancellationToken cancellationToken = default);
    public Task UpdateIncomeAsync(IncomeModel income, CancellationToken cancellationToken = default);
    public Task DeleteIncomeAsync(int id, CancellationToken cancellationToken = default);
}