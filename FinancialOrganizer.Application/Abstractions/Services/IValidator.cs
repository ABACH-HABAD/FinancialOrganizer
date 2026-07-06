using FinancialOrganizer.Application.Services.Validation;

namespace FinancialOrganizer.Application.Abstractions.Services;

public interface IValidator<T>
{
    public ValidationResult Validate(T value);
}

public interface IValidator
{
    public const string Absent = "отсутствует";
    public const string CanNotBeEmpty = "не может быть пустым";
    public const string MustHaveBeen = "должно быть";
}