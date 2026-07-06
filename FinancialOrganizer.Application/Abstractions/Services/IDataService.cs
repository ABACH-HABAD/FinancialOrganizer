using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Application.Abstractions.Services;

public interface IDataService<T>
{
    public Task<DataResult<T>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<DataResult<List<T>>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task<ServiceResult> AddAsync(T data, CancellationToken cancellationToken = default);

    public Task<ServiceResult> UpdateAsync(T data, CancellationToken cancellationToken = default);

    public Task<ServiceResult> DeleteAsync(T data, CancellationToken cancellationToken = default);
}