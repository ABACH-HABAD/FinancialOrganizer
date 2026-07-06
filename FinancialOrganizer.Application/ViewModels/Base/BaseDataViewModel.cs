using Microsoft.Extensions.DependencyInjection;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.ViewModels.Base.DataRequests;

namespace FinancialOrganizer.Application.ViewModels.Base;

public abstract class BaseDataViewModel
(
    IScopeService scopeService,
    IMessageService messageService,
    IDialogService dialogService,
    IResultMessageService resultMessageService
) : BaseViewModel
{
    protected readonly IScopeService _scopeService = scopeService;
    protected readonly IMessageService _messageService = messageService;
    protected readonly IDialogService _dialogService = dialogService;
    protected readonly IResultMessageService _resultMessageService = resultMessageService;

    //Общие методы
    internal async Task LoadDataAsync<TService, TData>(LoadDataRequest<TData> dataRequest, CancellationToken cancellationToken = default) where TService : IDataService<TData>
    {
        using IServiceScope scope = _scopeService.CreateScope();
        TService service = scope.ServiceProvider.GetRequiredService<TService>();

        DataResult<List<TData>> dataResult = await service.GetAllAsync(cancellationToken).ConfigureAwait(false);
        if (!dataResult.IsSuccess)
        {
            _resultMessageService.ShowResultMessage(dataResult);
            return;
        }

        List<TData> dataList = dataResult.Data!;

        dataRequest.DataCollection.Clear();
        foreach (TData data in dataList)
        {
            dataRequest.DataCollection.Add(data);
        }
    }

    internal async Task AddDataAsync<TService, TDialogViewModel, TData>(CreateDataRequest createDataRequest, CancellationToken cancellationToken = default)
    where TService : IDataService<TData>
    where TDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TData>
    where TData : BaseModel
    {
        DialogResult<TData> dialogResult = await _dialogService.ShowCreateDialogAsync<TDialogViewModel, TData>(createDataRequest.DialogTitle, createDataRequest.RequredData);
        if (dialogResult.IsSuccess)
        {
            using IServiceScope scope = _scopeService.CreateScope();
            TService service = scope.ServiceProvider.GetRequiredService<TService>();

            ServiceResult serviceResult = await service.AddAsync(dialogResult.Data!, cancellationToken).ConfigureAwait(false);
            _resultMessageService.ShowResultMessage(serviceResult);

            createDataRequest.DataReloadCommand.Execute(null);
        }
    }

    internal async Task UpdateDataAsync<TService, TDialogViewModel, TData>(UpdateDataRequest<TData> updateDateRequest, CancellationToken cancellationToken = default)
    where TService : IDataService<TData>
    where TDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TData>, IUpdateViewModel<TData>
    where TData : BaseModel
    {
        DialogResult<TData> dialogResult = await _dialogService.ShowUpdateDialogAsync<TDialogViewModel, TData>(updateDateRequest.DialogTitle, updateDateRequest.Data, updateDateRequest.RequredData);
        if (dialogResult.IsSuccess)
        {
            using IServiceScope scope = _scopeService.CreateScope();
            TService service = scope.ServiceProvider.GetRequiredService<TService>();

            ServiceResult serviceResult = await service.UpdateAsync(dialogResult.Data!, cancellationToken).ConfigureAwait(false);
            _resultMessageService.ShowResultMessage(serviceResult);

            updateDateRequest.DataReloadCommand.Execute(null);
        }
    }

    internal async Task DeleteDataAsync<TService, TData>(DeleteDataRequest<TData> deleteDataRequest, CancellationToken cancellationToken = default)
    where TService : IDataService<TData>
    where TData : BaseModel
    {
        DialogResult<TData> dialogResult = await _dialogService.ShowDeleteDialogAsync(deleteDataRequest.Title, deleteDataRequest.Message, deleteDataRequest.Data);
        if (dialogResult.IsSuccess)
        {
            using IServiceScope scope = _scopeService.CreateScope();
            TService service = scope.ServiceProvider.GetRequiredService<TService>();

            ServiceResult serviceResult = await service.DeleteAsync(deleteDataRequest.Data, cancellationToken).ConfigureAwait(false);
            _resultMessageService.ShowResultMessage(serviceResult);

            deleteDataRequest.DataReloadCommand.Execute(null);
        }
    }
}