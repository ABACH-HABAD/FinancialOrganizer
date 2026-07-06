namespace FinancialOrganizer.Application.Services.Results;

public class ServiceResult
{
    public const string OK = "OK";

    private string? _message;

    public required bool IsSuccess { get; init; }
    public virtual string? Message { get => IsSuccess ? OK : _message; init => _message = value; }

    public static ServiceResult Success()
    {
        return new() { IsSuccess = true };
    }

    public static ServiceResult Failure(string error)
    {
        return new() { IsSuccess = false, Message = error};
    }

    public override string? ToString()
    {
        return Message;
    }
}