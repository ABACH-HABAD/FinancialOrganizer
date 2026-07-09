using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class ProductRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IProductRepository
{
    public async Task<ProductModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        ProductModel? productModel = await _applicationContext.Products
        .ToProductModel()
        .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

        return productModel;
    }

    public async Task<List<ProductModel>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        List<ProductModel> products = await _applicationContext.Products
        .ToProductModel()
        .ToListAsync(cancellationToken);

        return products;
    }

    public async Task AddProductAsync(ProductModel product, CancellationToken cancellationToken = default)
    {
        ProductEntity productEnity = new()
        {
            ProductTypeId = product.ProductType!.Id,
            StoreId = product.Store!.Id
        };

        await _applicationContext.Products.AddAsync(productEnity, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateProductAsync(ProductModel productModel, CancellationToken cancellationToken = default)
    {
        ProductEntity productEnity = await _applicationContext.Products.FirstAsync(product => product.Id == productModel.Id, cancellationToken);

        productEnity.ProductTypeId = productModel.ProductType!.Id;
        productEnity.StoreId = productModel.Store!.Id;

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