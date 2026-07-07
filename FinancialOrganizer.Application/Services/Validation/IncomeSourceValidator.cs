using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class IncomeSourceValidator : IValidator<IncomeSourceModel>
{
    public ValidationResult Validate(IncomeSourceModel value)
    {
        List<string> errors = [];

        if (value == null) return ValidationResult.Failure("Источник дохожа " + IValidator.Absent);

        if (value.Description == null) errors.Add($"У источника дохода {IValidator.MustHaveBeen} описание");

        if (value.Description == string.Empty) errors.Add("Описание источника дохода " + IValidator.CanNotBeEmpty);

        if (value.Organization == null) errors.Add($"У источника дохода {IValidator.MustHaveBeen} организация");
        else
        {
            if (value.Organization.Name == null) errors.Add($"У организации {IValidator.MustHaveBeen} название");

            if (value.Organization.Name == string.Empty) errors.Add("Название организации " + IValidator.CanNotBeEmpty);
        }

        if (errors.Count > 0) return ValidationResult.Failure(errors);
        else return ValidationResult.Success();
    }
}