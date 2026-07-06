using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Abstractions.ViewModels;

public interface IDataViewModel<T> where T : BaseModel
{
    public T Data { get; }
}