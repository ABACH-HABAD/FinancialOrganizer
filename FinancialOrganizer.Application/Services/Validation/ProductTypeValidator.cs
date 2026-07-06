using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Services.Validation;

public class ProductTypeValidator : IValidator<ProductTypeModel>
{
    public ValidationResult Validate(ProductTypeModel value)
    {
        List<string> errors = [];

        if (value == null) return ValidationResult.Failure("Тип продукта " + IValidator.Absent);

        if (value.Name == null) errors.Add($"У типа продукта {IValidator.MustHaveBeen} название");

        if (value.Name == string.Empty) errors.Add("Название типа продукта " + IValidator.CanNotBeEmpty);

        if (value.Category == null) errors.Add($"У типа продукта {IValidator.MustHaveBeen} категория");
        else
        {
            if (value.Category.Name == null) errors.Add($"У категории продукта {IValidator.MustHaveBeen} название");

            if (value.Category.Name == string.Empty) errors.Add("Название категории продукта " + IValidator.CanNotBeEmpty);
        }

        if (errors.Count > 0) return ValidationResult.Failure(errors);
        else return ValidationResult.Success();
    }
}