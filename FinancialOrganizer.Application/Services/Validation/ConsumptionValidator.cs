using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class ConsumptionValidator
(
    IValidator<BaseTransactionModel> transactionValidator,
    IValidator<ProductModel> productValidator,
    IValidator<ConsumptionTypeModel> consumptionTypeValidator
) : IValidator<ConsumptionModel>
{
    public ValidationResult Validate(ConsumptionModel value)
    {
        List<string> errors = [];

        if (value == null) return ValidationResult.Failure("Расход " + IValidator.Absent);

        ValidationResult transactionResult = transactionValidator.Validate(value);
        if (!transactionResult.IsSuccess) errors.Add(transactionResult.Message!);

        ValidationResult consumptionTypeResult = consumptionTypeValidator.Validate(value.ConsumptionType);
        if (!consumptionTypeResult.IsSuccess) errors.Add(consumptionTypeResult.Message!);

        ValidationResult productValidatorResult = productValidator.Validate(value.Product);
        if (!productValidatorResult.IsSuccess) errors.Add(productValidatorResult.Message!);

        if (value.Count <= 0) errors.Add("Количество не может быть меньше или равно нулю");

        if (errors.Count > 0) return ValidationResult.Failure(errors);
        else return ValidationResult.Success();
    }
}
