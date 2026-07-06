using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class ProductSelector
{
    public static Expression<Func<ProductEntity, ProductModel>> ToProductModel = product =>
    new ProductModel
    {
        Id = product.Id,
        Name = product.Name,
        ProductType = product.ProductType != null ?
        new ProductTypeModel
        {
            Id = product.ProductType.Id,
            Name = product.ProductType.Name,
            Category = product.ProductType.ProdcutCategory != null ?
            new ProductCategoryModel
            {
                Id = product.ProductType.ProdcutCategory.Id,
                Name = product.ProductType.ProdcutCategory.Name
            } : null
        } : null,
        Store = product.Store != null ?
        new StoreModel
        {
            Id = product.Store.Id,
            Address = product.Store.Address,
            Region = product.Store.Region != null ?
            new RegionModel
            {
                Id = product.Store.Region.Id,
                Name = product.Store.Region.Name
            } : null,
            Organization = product.Store.Organization != null ?
            new OrganizationModel
            {
                Id = product.Store.Organization.Id,
                Name = product.Store.Organization.Name
            } : null
        } : null
    };
}