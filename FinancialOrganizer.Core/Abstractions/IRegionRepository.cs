using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IRegionRepository
{
    public Task<RegionModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<RegionModel?> GetByNameAsync(string regionName, CancellationToken cancellationToken = default);
    public Task<List<RegionModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddRegionAsync(string regionName, CancellationToken cancellationToken = default);

    public Task UpdateRegionAsync(RegionModel region, CancellationToken cancellationToken = default);

    public Task DeleteRegionAsync(int regionId, CancellationToken cancellationToken = default);
    public Task DeleteRegionAsync(string regionName, CancellationToken cancellationToken = default);
}