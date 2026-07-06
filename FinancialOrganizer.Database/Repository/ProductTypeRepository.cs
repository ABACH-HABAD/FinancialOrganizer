using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class ProductTypeRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IProductTypeRepository
{
    public async Task<ProductTypeModel?> GetByIdAsync(int productTypeId, CancellationToken cancellationToken = default)
    {
        ProductTypeModel? productType = await _applicationContext.ProductTypes
        .ToProdcutModels()
        .FirstOrDefaultAsync(type => type.Id == productTypeId, cancellationToken);

        return productType;
    }

    public async Task<List<ProductTypeModel>> GetAllAsync(CancellationToken cancellationToken)
    {
        List<ProductTypeModel> productTypes = await _applicationContext.ProductTypes
        .ToProdcutModels()
        .ToListAsync(cancellationToken);

        return productTypes;
    }

    public async Task<List<ProductTypeModel>> GetAllByCategoryAsync(int categotyId, CancellationToken cancellationToken = default)
    {
        List<ProductTypeModel> productTypes = await _applicationContext.ProductTypes
        .Where(type => type.ProdcutCategoryId == categotyId)
        .ToProdcutModels()
        .ToListAsync(cancellationToken);

        return productTypes;
    }

    public async Task<List<ProductTypeModel>> GetAllByCategoryAsync(ProductCategoryModel productCategory, CancellationToken cancellationToken = default)
    {
        List<ProductTypeModel> productTypes = await _applicationContext.ProductTypes
        .Where(type => type.ProdcutCategoryId == productCategory.Id)
        .ToProdcutModels()
        .ToListAsync(cancellationToken);

        return productTypes;
    }

    public async Task AddProductTypeAsync(ProductTypeModel productTypeModel, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ProductTypes.AddAsync(
        new ProductTypeEntity
        {
            Name = productTypeModel.Name,
            ProdcutCategoryId = productTypeModel.Category!.Id
        }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateProductTypeAsync(ProductTypeModel productTypeModel, CancellationToken cancellationToken = default)
    {
        ProductTypeEntity productTypeEntity = await _applicationContext.ProductTypes.FirstAsync(type => productTypeModel.Id  == type.Id, cancellationToken);

        productTypeEntity.Name = productTypeModel.Name;
        productTypeEntity.ProdcutCategoryId = productTypeModel.Category!.Id;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteProductTypeAsync(int productTypeId, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ProductTypes
        .Where(type => type.Id == productTypeId)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}