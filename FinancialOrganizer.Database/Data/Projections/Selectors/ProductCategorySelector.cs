using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class ProductCategorySelector
{
    public static Expression<Func<ProductCategoryEntity, ProductCategoryModel>> ToProductCategoryModel = productCategory =>
        new ProductCategoryModel
        {
            Id = productCategory.Id,
            Name = productCategory.Name,
            ProductTypes = productCategory.ProductTypes
            .Select
            (
                product => new ProductTypeModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Category = product.ProdcutCategory != null ?
                    new ProductCategoryModel
                    {
                        Id = product.ProdcutCategory.Id,
                        Name = product.ProdcutCategory.Name,
                    } : null
                }
            ).ToList()
        };
}