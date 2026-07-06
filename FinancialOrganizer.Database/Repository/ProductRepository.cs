using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class ProductRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IProductRepository
{
    public async Task<List<ProductModel>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        List<ProductModel> products = await _applicationContext.Products
        .ToProductModels()
        .ToListAsync(cancellationToken);

        return products;
    }

    public async Task AddProductAsync(ProductModel product, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Products.AddAsync
        (
        new ProductEntity
        {
            Name = product.Name,
            ProductTypeId = product.ProductType!.Id,
            StoreId = product.Store!.Id
        },
        cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteProductAsync(int prodcutId, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Products
        .Where(product => product.Id == prodcutId)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}