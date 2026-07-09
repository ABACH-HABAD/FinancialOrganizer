using System.Linq.Expressions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data.Projections.Selectors;

internal static class ConsumptionSelector
{
    public static Expression<Func<ConsumptionEntity, ConsumptionModel>> ToConsumptionModel = consumption =>
    new ConsumptionModel
    {
        Id = consumption.Id,
        Price = consumption.Price,
        Time = consumption.Time,
        PaymentType = new PaymentTypeModel
        {
            Id = consumption.PaymentType.Id,
            Name = consumption.PaymentType.Name,
        },
        Count = consumption.Count,
        ConsumptionType = new ConsumptionTypeModel
        {
            Id = consumption.ConsumptionType.Id,
            Name = consumption.ConsumptionType.Name
        },
        Product = new ProductModel()
        {
            Id = consumption.Product.Id,
            ProductType = new ProductTypeModel
            {
                Id = consumption.Product.ProductType.Id,
                Name = consumption.Product.ProductType.Name,
                Category = new ProductCategoryModel
                {
                    Id = consumption.Product.ProductType.ProdcutCategory.Id,
                    Name = consumption.Product.ProductType.ProdcutCategory.Name
                }
            }
        }
    };
}