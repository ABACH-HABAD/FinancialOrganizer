using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;
using Microsoft.Data.Sqlite;
using FinancialOrganizer.Core.Exceptions;

namespace FinancialOrganizer.Database.Repository;

public class ProductCategoryRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IProductCategoryRepository
{
    public async Task<ProductCategoryModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        ProductCategoryModel? category = await _applicationContext.ProductCategories
        .ToProductCategoryModel()
        .FirstOrDefaultAsync(category => category.Id == id, cancellationToken);

        return category;
    }

    public async Task<List<ProductCategoryModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<ProductCategoryModel> categories = await _applicationContext.ProductCategories
        .ToProductCategoryModel()
        .ToListAsync(cancellationToken);

        return categories;
    }

    public async Task AddProductCategoryAsync(string productCategotyName, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ProductCategories.AddAsync(new ProductCategoryEntity { Name = productCategotyName }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddProductCategoryAsync(ProductCategoryModel productCategoty, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ProductCategories.AddAsync(new ProductCategoryEntity { Name = productCategoty.Name }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateProductCategoryAsync(ProductCategoryModel productCategoty, CancellationToken cancellationToken = default)
    {
        ProductCategoryEntity productCategoryEntity = await _applicationContext.ProductCategories.FirstAsync(productCategoty => productCategoty.Id == productCategoty.Id, cancellationToken);

        productCategoryEntity.Name = productCategoty.Name;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteProductCategoryAsync(int productCategotyId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _applicationContext.ProductCategories
            .Where(productCategory => productCategory.Id == productCategotyId)
            .ExecuteDeleteAsync(cancellationToken);

            await _applicationContext.SaveChangesAsync(cancellationToken);
        }
        catch(SqliteException)
        {
            throw new DeleteOperationException();
        }
    }

    public async Task DeleteProductCategoryAsync(string productCategotyName, CancellationToken cancellationToken = default)
    {
        try
        {
            await _applicationContext.ProductCategories
            .Where(productCategory => productCategory.Name == productCategotyName)
            .ExecuteDeleteAsync(cancellationToken);

            await _applicationContext.SaveChangesAsync(cancellationToken);
        }
        catch (SqliteException)
        {
            throw new DeleteOperationException();
        }
    }
}