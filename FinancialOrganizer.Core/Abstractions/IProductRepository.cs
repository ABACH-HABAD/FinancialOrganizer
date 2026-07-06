using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IProductRepository
{
    public Task<List<ProductModel>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    public Task AddProductAsync(ProductModel product, CancellationToken cancellationToken = default);
    public Task DeleteProductAsync(int prodcutId, CancellationToken cancellationToken = default);
}