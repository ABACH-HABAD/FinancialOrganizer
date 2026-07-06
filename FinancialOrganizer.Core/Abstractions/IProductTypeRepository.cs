using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IProductTypeRepository
{
    public Task<ProductTypeModel?> GetByIdAsync(int productTypeId, CancellationToken cancellationToken = default);
    public Task<List<ProductTypeModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddProductTypeAsync(ProductTypeModel productType, CancellationToken cancellationToken = default);

    public Task UpdateProductTypeAsync(ProductTypeModel productType, CancellationToken cancellationToken = default);

    public Task DeleteProductTypeAsync(int productTypeId, CancellationToken cancellationToken = default);
}