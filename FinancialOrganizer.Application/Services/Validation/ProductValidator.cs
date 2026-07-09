using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class ProductValidator(IValidator<StoreModel> storeValidator, IValidator<ProductTypeModel> productTypeValidator) : IValidator<ProductModel>
{
    public ValidationResult Validate(ProductModel value)
    {
        if (value == null) return ValidationResult.Failure("Продукт " + IValidator.Absent);

        ValidationResult storeResult = storeValidator.Validate(value.Store!);
        if (!storeResult.IsSuccess) return storeResult;

        ValidationResult productTypeResult = productTypeValidator.Validate(value.ProductType!);
        if (!productTypeResult.IsSuccess) return productTypeResult;

        else return ValidationResult.Success();
    }
}