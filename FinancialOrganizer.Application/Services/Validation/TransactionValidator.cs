using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Application.Services.Validation;

public class TransactionValidator(IValidator<PaymentTypeModel> paymentTypeValidator) : IValidator<BaseTransactionModel>
{
    public ValidationResult Validate(BaseTransactionModel value)
    {
        List<string> errors = [];

        if (value == null) return ValidationResult.Failure("Операция " + IValidator.Absent);

        ValidationResult paymentTypeValidationResult = paymentTypeValidator.Validate(value.PaymentType);
        if (!paymentTypeValidationResult.IsSuccess) errors.Add(paymentTypeValidationResult.Message!);

        if (value.Price <= 0) errors.Add("Сумма не может быть меньше или равна нулю");

        if (value.Time > DateTime.Now) errors.Add("Недействительная дата и время операции");

        if (errors.Count > 0) return ValidationResult.Failure(errors);
        return ValidationResult.Success();
    }
}
