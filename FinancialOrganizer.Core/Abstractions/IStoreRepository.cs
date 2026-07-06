using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IStoreRepository
{
    public Task<StoreModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<List<StoreModel>> GetAllAsync(CancellationToken cancellationToken = default);
    public Task<List<StoreModel>> GetAllByRegionAsync(int regionId, CancellationToken cancellationToken = default);
    public Task<List<StoreModel>> GetAllByOrganizationAsync(int organizationId, CancellationToken cancellationToken = default);

    public Task AddStoreAsync(StoreModel storeModel, CancellationToken cancellationToken = default);

    public Task UpdateStoreAsync(StoreModel storeModel, CancellationToken cancellationToken = default);

    public Task DeleteStoreAsync(int storeId, CancellationToken cancellationToken = default);
}