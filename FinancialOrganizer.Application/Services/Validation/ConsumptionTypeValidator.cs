using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class ConsumptionTypeValidator : IValidator<ConsumptionTypeModel>
{
    public ValidationResult Validate(ConsumptionTypeModel value)
    {
        if (value == null) return ValidationResult.Failure("Тип расходов " + IValidator.Absent);

        if (value.Name == null) return ValidationResult.Failure($"У тип расходов {IValidator.MustHaveBeen} название");

        if (value.Name == string.Empty) return ValidationResult.Failure("Тип расходов  " + IValidator.CanNotBeEmpty);

        return ValidationResult.Success();
    }
}