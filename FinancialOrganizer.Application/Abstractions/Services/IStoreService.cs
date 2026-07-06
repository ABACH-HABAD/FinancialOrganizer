using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Application.Abstractions.Services;

public interface IStoreService : IDataService<StoreModel>
{
    public Task<DataResult<List<StoreModel>>> GetAllByRegionAsync(RegionModel regionModel, CancellationToken cancellationToken = default);
    public Task<DataResult<List<StoreModel>>> GetAllByRegionAsync(int regionId, CancellationToken cancellationToken = default);
    public Task<DataResult<List<StoreModel>>> GetAllByOrganizationAsync(OrganizationModel organizationModel, CancellationToken cancellationToken = default);
    public Task<DataResult<List<StoreModel>>> GetAllByOrganizationAsync(int organizationId, CancellationToken cancellationToken = default);
}