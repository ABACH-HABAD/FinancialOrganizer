using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Test.ServicesTests;

public abstract class BaseDataServiceTests<T> where T : BaseModel
{
    protected virtual string DeleteErrorMessage { get; } = "Данные получить не удалось";

    private const string ExpectedErrorMessage = "Произошла ошибка";
    private const string UnExpectedErrorMessage = "Ошибка не произошла";
    private const string CompareFailMessage = "Объекты не равны";

    protected abstract Task RunTestAsync(Func<IDataService<T>, Task> test);

    protected abstract bool Compare(T? model1, T? model2);

    protected ServiceResult Result(in bool isErrorExpected, in string expectedErrorMessage, in T model, in DataResult<T> result)
    {
        if (!result.IsSuccess != isErrorExpected) return ServiceResult.Failure(result.Message ?? ExpectedErrorMessage);

        if (expectedErrorMessage != result.Message) return ServiceResult.Failure(result.Message ?? ExpectedErrorMessage);

        if (result.IsSuccess == true)
        {
            bool compareResult = Compare(model, result.Data);
            if (compareResult) return ServiceResult.Success();
            else return ServiceResult.Failure(CompareFailMessage);
        }

        return ServiceResult.Success();
    }

    private static async Task<DataResult<T>> RunServiceOperationsAsync(params List<(Delegate function, T? data)> operations)
    {
        T? previewData = null;

        ServiceResult result = null!;
        foreach (var (function, data) in operations)
        {
            try
            {
                if (function is Func<CancellationToken, Task<ServiceResult>> operation) result = await operation(default);
                else if (function is Func<int, CancellationToken, Task<ServiceResult>> idOperation) result = await idOperation(data!.Id, default);
                else if (function is Func<int, CancellationToken, Task<DataResult<T>>> idWithOutputOperation) result = await idWithOutputOperation(data!.Id, default);
                else if (function is Func<T, CancellationToken, Task<ServiceResult>> dataOperation) result = await dataOperation(data ?? previewData!, default);
                else if (function is Func<T, CancellationToken, Task<DataResult<T>>> dataWithOutputOperation) result = await dataWithOutputOperation(data ?? previewData!, default);
                else throw new Exception("Операция не подерживается");
            }
            catch (Exception ex)
            {
                result = ServiceResult.Failure(ex.Message);
            }

            if (!result.IsSuccess) return DataResult<T>.Failure(result.Message ?? "Произошла ошибка");
            else continue;
        }

        if (result != null)
        {
            if (result is DataResult<T> dataResult) return dataResult;
            else if (result.IsSuccess) return DataResult<T>.Success(null!);
            else return DataResult<T>.Failure(result.Message!);
        }
        else throw new Exception("Ни одна задача не выполнена успешно");
    }

    protected async Task<DataResult<T>> CreateTestAsync(IDataService<T> service, T model)
    {
        Func<T, CancellationToken, Task<ServiceResult>> add = service.AddAsync;
        Func<int, CancellationToken, Task<DataResult<T>>> get = service.GetByIdAsync;

        return await RunServiceOperationsAsync
        (
            (add, model),
            (get, model)
        );
    }

    protected async Task<DataResult<T>> DeleteTestAsync(IDataService<T> service, T model)
    {
        Func<T, CancellationToken, Task<ServiceResult>> delete = service.DeleteAsync;
        Func<int, CancellationToken, Task<DataResult<T>>> get = service.GetByIdAsync;

        DataResult<T> result = await RunServiceOperationsAsync
        (
            (delete, model),
            (get, model)
        );
        if (!result.IsSuccess && result.Message == DeleteErrorMessage) return DataResult<T>.Success(result.Data);
        else return result;
    }

    protected async Task<DataResult<T>> FullDeleteTestAsync(IDataService<T> service, T model)
    {
        Func<T, CancellationToken, Task<ServiceResult>> add = service.AddAsync;
        Func<T, CancellationToken, Task<ServiceResult>> delete = service.DeleteAsync;
        Func<int, CancellationToken, Task<DataResult<T>>> get = service.GetByIdAsync;

        DataResult<T> result = await RunServiceOperationsAsync
        (
            (add, model),
            (delete, model),
            (get, model)
        );
        if (!result.IsSuccess && result.Message == DeleteErrorMessage) return DataResult<T>.Success(result.Data);
        else return result;
    }

    protected async Task<DataResult<T>> UpdateTestAsync(IDataService<T> service, T model)
    {
        Func<T, CancellationToken, Task<ServiceResult>> update = service.UpdateAsync;
        Func<int, CancellationToken, Task<DataResult<T>>> get = service.GetByIdAsync;

        return await RunServiceOperationsAsync
        (
            (update, model),
            (get, model)
        );
    }

    protected async Task<DataResult<T>> FullUpdateTestAsync(IDataService<T> service, T model, T nextModel)
    {
        Func<T, CancellationToken, Task<ServiceResult>> add = service.AddAsync;
        Func<T, CancellationToken, Task<ServiceResult>> update = service.UpdateAsync;
        Func<int, CancellationToken, Task<DataResult<T>>> get = service.GetByIdAsync;

        return await RunServiceOperationsAsync
        (
            (add, model),
            (update, nextModel),
            (get, nextModel)
        );
    }
}