using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Services.Validation;

public class IncomeValidator(IValidator<BaseTransactionModel> transactionValidator, IValidator<IncomeSourceModel> incomeSourceValidator) : IValidator<IncomeModel>
{
    public ValidationResult Validate(IncomeModel value)
    {
        List<string> errors = [];

        if (value == null) return ValidationResult.Failure("Доход " + IValidator.Absent);

        ValidationResult transactionResult = transactionValidator.Validate(value);
        if (!transactionResult.IsSuccess) errors.Add(transactionResult.Message!);

        ValidationResult incomeSourceResult = incomeSourceValidator.Validate(value.IncomeSource);
        if (!incomeSourceResult.IsSuccess) errors.Add(incomeSourceResult.Message!);

        if (errors.Count > 0) return ValidationResult.Failure(errors);
        else return ValidationResult.Success();
    }
}