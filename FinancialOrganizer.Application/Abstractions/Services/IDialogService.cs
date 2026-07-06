using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;

namespace FinancialOrganizer.Application.Abstractions.Services;

public interface IDialogService
{
    public Task<DialogResult<TResult>> ShowDialogAsync<TViewModel, TResult>
    (
        string title,
        TResult? modelData = null,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
    where TResult : BaseModel;

    public Task<DialogResult<TResult>> ShowCreateDialogAsync<TViewModel, TResult>
    (
        string title,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
    where TResult : BaseModel;

    public Task<DialogResult<TResult>> ShowUpdateDialogAsync<TViewModel, TResult>
    (
        string title,
        TResult? modelData = null,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>, IUpdateViewModel<TResult>
    where TResult : BaseModel;

    public Task<DialogResult<TResult>> ShowDeleteDialogAsync<TViewModel, TResult>
    (
        string title,
        TResult? modelData = null,
        object[]? requredData = null
    )
    where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
    where TResult : BaseModel;

    public Task<DialogResult<TResult>> ShowDeleteDialogAsync<TResult>
    (
        string title,
        string message,
        TResult? modelData
    )
    where TResult : BaseModel;
}