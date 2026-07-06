using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Abstractions.ViewModels;

public interface IUpdateViewModel<T> : IDataViewModel<T> where T : BaseModel
{
    /// <summary>
    /// Use ONLY in update dialogs. 
    /// Set model data in all fields
    /// </summary>
    /// <param name="data"></param>
    public void SetData(T data);
}