using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;

namespace FinancialOrganizer.Wpf.Classes.Services;

public class WindowDialogService(IServiceProvider serviceProvider, IViewModelViewMap viewModelViewMap, IMessageService messageService) : IDialogService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private readonly IViewModelViewMap _viewModelViewMap = viewModelViewMap;
    private readonly IMessageService _messageService = messageService;

    public async Task<DialogResult<TResult>> ShowDialogAsync<TViewModel, TResult>
    (
        string title,
        TResult? modelData = null,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
    where TResult : BaseModel
    {
        TViewModel dialogView = _serviceProvider.GetRequiredService<TViewModel>();
        
        if (dialogView is IDataRequirableViewModel requirableView && requredData != null) requirableView.LoadData(requredData);
        if (dialogView is IUpdateViewModel<TResult> updateView && modelData != null) updateView.SetData(modelData);

        if (_serviceProvider.GetRequiredService(_viewModelViewMap.ViewsMap[typeof(TViewModel)]) is not Window dialogWindow) throw new Exception();

        dialogView.DialogComplete += (sender, eventArgs) =>
        {
            dialogWindow.DialogResult = dialogView.DialogResult;
            dialogWindow.Close();
        };

        dialogWindow.Title = title;
        dialogWindow.DataContext = dialogView;
        dialogWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;

        dialogWindow.ShowDialog();

        if (dialogView.DialogResult)
        {
            return new DialogResult<TResult>
            {
                IsSuccess = true,
                Data = dialogView.Data
            };
        }
        else
        {
            return new DialogResult<TResult>
            {
                IsSuccess = false
            };
        }

    }

    public async Task<DialogResult<TResult>> ShowCreateDialogAsync<TViewModel, TResult>
    (
        string title,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
    where TResult : BaseModel
    {
        return await ShowDialogAsync<TViewModel, TResult>(title, requredData: requredData);
    }

    public async Task<DialogResult<TResult>> ShowUpdateDialogAsync<TViewModel, TResult>
    (
        string title,
        TResult? modelData = null,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>, IUpdateViewModel<TResult>
    where TResult : BaseModel
    {
        return await ShowDialogAsync<TViewModel, TResult>(title, modelData, requredData);
    }

    public async Task<DialogResult<TResult>> ShowDeleteDialogAsync<TViewModel, TResult>
    (
        string title,
        TResult? modelData = null,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
    where TResult : BaseModel
    {
        return await ShowDialogAsync<TViewModel, TResult>(title, requredData: requredData);
    }

    public async Task<DialogResult<TResult>> ShowDeleteDialogAsync<TResult>
    (
        string title,
        string message,
        TResult? modelData
    )
    where TResult : BaseModel
    {
        bool question = _messageService.ShowQuestionMessage(message, title);
        return new DialogResult<TResult> { IsSuccess = question, Data = modelData };
    }
}