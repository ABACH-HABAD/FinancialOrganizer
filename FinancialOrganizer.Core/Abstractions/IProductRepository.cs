using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IProductRepository
{
    public Task<ProductModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<List<ProductModel>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    public Task AddProductAsync(ProductModel product, CancellationToken cancellationToken = default);
    public Task UpdateProductAsync(ProductModel product, CancellationToken cancellationToken = default);
    public Task DeleteProductAsync(int prodcutId, CancellationToken cancellationToken = default);
}