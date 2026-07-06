using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Services.Validation;

public class RegionValidator : IValidator<RegionModel>
{
    public ValidationResult Validate(RegionModel value)
    {
        if (value == null) return ValidationResult.Failure("Регион " + IValidator.Absent);

        if (value.Name == null) return ValidationResult.Failure($"У региона {IValidator.MustHaveBeen} название");

        if (value.Name == string.Empty) return ValidationResult.Failure("Название региона " + IValidator.CanNotBeEmpty);

        return ValidationResult.Success();
    }
}