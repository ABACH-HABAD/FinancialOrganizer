using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class StoreValidator : IValidator<StoreModel>
{
    public ValidationResult Validate(StoreModel value)
    {
        List<string> errors = [];

        if (value == null) return ValidationResult.Failure("Магазин " + IValidator.Absent);

        if (value.Organization == null) errors.Add($"У магазина {IValidator.MustHaveBeen} организация");
        else
        {
            if (value.Organization.Name == null) errors.Add($"У организации {IValidator.MustHaveBeen} название");

            if (value.Organization.Name == string.Empty) errors.Add("Название организации " + IValidator.CanNotBeEmpty);
        }

        if (value.Address != null)
        {
            if (value.Address == string.Empty) errors.Add("Неверный формат адреса");
        }

        if (value.Region == null) errors.Add($"У магазина {IValidator.MustHaveBeen} регион");
        else
        {
            if (value.Region.Name == null) errors.Add($"У региона {IValidator.MustHaveBeen} название");

            if (value.Region.Name == string.Empty) errors.Add("Название региона " + IValidator.CanNotBeEmpty);
        }

        if (errors.Count > 0) return ValidationResult.Failure(errors);
        else return ValidationResult.Success();
    }
}