using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal class ProductTypeSelector
{
    public static Expression<Func<ProductTypeEntity, ProductTypeModel>> ToProductTypeModel = type =>
    new ProductTypeModel
    {
        Id = type.Id,
        Name = type.Name,
        Category = type.ProdcutCategory != null ?
        new ProductCategoryModel
        {
            Id = type.ProdcutCategory.Id,
            Name = type.ProdcutCategory.Name
        } : null
    };
}
