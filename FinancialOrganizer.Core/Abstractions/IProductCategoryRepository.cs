using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IProductCategoryRepository
{
    public Task<ProductCategoryModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<List<ProductCategoryModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddProductCategoryAsync(string productCategotyName, CancellationToken cancellationToken = default);
    public Task AddProductCategoryAsync(ProductCategoryModel productCategoty, CancellationToken cancellationToken = default);

    public Task UpdateProductCategoryAsync(ProductCategoryModel productCategoty, CancellationToken cancellationToken = default);

    public Task DeleteProductCategoryAsync(int productCategotyId, CancellationToken cancellationToken = default);
    public Task DeleteProductCategoryAsync(string productCategotyName, CancellationToken cancellationToken = default);
}