using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class RegionRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IRegionRepository
{

    public async Task<RegionModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        RegionModel? region = await _applicationContext.Regions
        .ToRegionModel()
        .FirstOrDefaultAsync(region => region.Id == id, cancellationToken);

        return region;
    }

    public async Task<RegionModel?> GetByNameAsync(string regionName, CancellationToken cancellationToken = default)
    {
        RegionModel? region = await _applicationContext.Regions
        .ToRegionModel()
        .FirstOrDefaultAsync(region => region.Name == regionName, cancellationToken);

        return region;
    }

    public async Task<List<RegionModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<RegionModel> regions = await _applicationContext.Regions.ToRegionModel().ToListAsync(cancellationToken);
        return regions;
    }

    public async Task AddRegionAsync(string regionName, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Regions.AddAsync(new RegionEntity() { Name = regionName }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateRegionAsync(RegionModel regionModel, CancellationToken cancellationToken = default)
    {
        RegionEntity regionEntity = await _applicationContext.Regions.FirstAsync(region => region.Id == regionModel.Id, cancellationToken);

        regionEntity.Name = regionModel.Name;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteRegionAsync(int regionId, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Regions
        .Where(region => region.Id == regionId)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteRegionAsync(string regionName, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Regions
        .Where(region => region.Name == regionName)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}