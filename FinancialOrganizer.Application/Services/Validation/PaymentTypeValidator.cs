using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class PaymentTypeValidator : IValidator<PaymentTypeModel>
{
    public ValidationResult Validate(PaymentTypeModel value)
    {
        if (value == null) return ValidationResult.Failure("Тип оплаты " + IValidator.Absent);

        if (value.Name == null) return ValidationResult.Failure($"У типа оплаты {IValidator.MustHaveBeen} название");

        if (value.Name == string.Empty) return ValidationResult.Failure("Название типа оплаты " + IValidator.CanNotBeEmpty);

        return ValidationResult.Success();
    }
}