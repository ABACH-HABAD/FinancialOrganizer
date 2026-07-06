using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class OrganizationValidator : IValidator<OrganizationModel>
{
    public ValidationResult Validate(OrganizationModel value)
    {
        if (value == null) return ValidationResult.Failure("Организация "+IValidator.Absent);

        if (value.Name == null) return ValidationResult.Failure($"У организации {IValidator.MustHaveBeen} название");

        if (value.Name == string.Empty) return ValidationResult.Failure("Название организации " + IValidator.CanNotBeEmpty);

        return ValidationResult.Success();
    }
}