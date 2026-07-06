using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class ProductCategoryValidator : IValidator<ProductCategoryModel>
{
    public ValidationResult Validate(ProductCategoryModel value)
    {
        if (value == null) return ValidationResult.Failure("Категория продукта " + IValidator.Absent);

        if (value.Name == null) return ValidationResult.Failure($"У категории продукта {IValidator.MustHaveBeen} название");

        if (value.Name == string.Empty) return ValidationResult.Failure("Название категории продукта " + IValidator.CanNotBeEmpty);

        return ValidationResult.Success();
    }
}