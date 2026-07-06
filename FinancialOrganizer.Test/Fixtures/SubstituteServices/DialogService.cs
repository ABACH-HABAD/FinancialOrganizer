using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Test.Fixtures.SubstituteServices;

public class DialogService : IDialogService
{
    public Task<DialogResult<TResult>> ShowCreateDialogAsync<TViewModel, TResult>(string title, object[]? requredData = null)
        where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
        where TResult : BaseModel
    {
        throw new NotImplementedException();
    }

    public Task<DialogResult<TResult>> ShowDeleteDialogAsync<TViewModel, TResult>(string title, TResult? modelData = null, object[]? requredData = null)
        where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
        where TResult : BaseModel
    {
        throw new NotImplementedException();
    }

    public Task<DialogResult<TResult>> ShowDeleteDialogAsync<TResult>(string title, string message, TResult? modelData) where TResult : BaseModel
    {
        throw new NotImplementedException();
    }

    public Task<DialogResult<TResult>> ShowDialogAsync<TViewModel, TResult>(string title, TResult? modelData = null, object[]? requredData = null)
        where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>
        where TResult : BaseModel
    {
        throw new NotImplementedException();
    }

    public Task<DialogResult<TResult>> ShowUpdateDialogAsync<TViewModel, TResult>(string title, TResult? modelData = null, object[]? requredData = null)
        where TViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<TResult>, IUpdateViewModel<TResult>
        where TResult : BaseModel
    {
        throw new NotImplementedException();
    }
}
