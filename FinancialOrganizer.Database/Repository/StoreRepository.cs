using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class StoreRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IStoreRepository
{
    public async Task<StoreModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        StoreModel? store = await _applicationContext.Stores
        .ToStoreModel()
        .FirstOrDefaultAsync(store => store.Id == id, cancellationToken);

        return store;
    }

    public async Task<List<StoreModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<StoreModel> stores = await _applicationContext.Stores
        .ToStoreModel()
        .ToListAsync(cancellationToken);

        return stores;
    }

    public async Task<List<StoreModel>> GetAllByOrganizationAsync(int organizationId, CancellationToken cancellationToken = default)
    {
        List<StoreModel> stores = await _applicationContext.Stores
        .Where(store => store.OrganizationId == organizationId)
        .ToStoreModel()
        .ToListAsync(cancellationToken);

        return stores;
    }

    public async Task<List<StoreModel>> GetAllByRegionAsync(int regionId, CancellationToken cancellationToken = default)
    {
        List<StoreModel> stores = await _applicationContext.Stores
        .Where(store => store.RegionId == regionId)
        .ToStoreModel()
        .ToListAsync(cancellationToken);

        return stores;
    }

    public async Task AddStoreAsync(StoreModel storeModel, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Stores.AddAsync(new StoreEntity()
        {
            Address = storeModel.Address,
            OrganizationId = storeModel.Organization!.Id,
            RegionId = storeModel.Region!.Id
        }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateStoreAsync(StoreModel storeModel, CancellationToken cancellationToken = default)
    {
        StoreEntity storeEntity = await _applicationContext.Stores.FirstAsync(store => store.Id == storeModel.Id, cancellationToken);

        storeEntity.Address = storeModel.Address;
        storeEntity.OrganizationId = storeModel.Organization!.Id;
        storeEntity.RegionId = storeModel.Region!.Id;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteStoreAsync(int storeId, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Stores
        .Where(store => store.Id == storeId)
        .ExecuteDeleteAsync(cancellationToken: cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}