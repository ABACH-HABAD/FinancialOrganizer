namespace FinancialOrganizer.Application.Services.Results;

public class DataResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static DataResult<T> Success(T? data)
    {
        return new DataResult<T> { IsSuccess = true, Data = data };
    }

    public static DataResult<T> Failure(string error, T? data = default)
    {
        return new DataResult<T> { IsSuccess = false, Message = error, Data = data };
    }
}