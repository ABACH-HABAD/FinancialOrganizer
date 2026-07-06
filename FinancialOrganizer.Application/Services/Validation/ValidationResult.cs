using FinancialOrganizer.Application.Services.Results;
using System.Text;

namespace FinancialOrganizer.Application.Services.Validation;

public class ValidationResult : ServiceResult
{
    public List<string> Errors { get; init; } = [];

    public override string? Message
    {
        get
        {
            if (IsSuccess) return OK;
            else
            {
                StringBuilder stringBuilder = new();
                foreach (string error in Errors)
                {
                    stringBuilder.Append(error);
                    stringBuilder.Append('\n');
                }
                return stringBuilder.ToString();
            }
        }
    }

    public static new ValidationResult Success()
    {
        return new ValidationResult { IsSuccess = true };
    }

    public static new ValidationResult Failure(string error)
    {
        return new ValidationResult { IsSuccess = false, Errors = [error] };
    }

    public static ValidationResult Failure(IEnumerable<string> errors)
    {
        return new ValidationResult { IsSuccess = false, Errors = [.. errors] };
    }
}