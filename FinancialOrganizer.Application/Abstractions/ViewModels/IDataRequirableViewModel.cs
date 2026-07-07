using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Abstractions.ViewModels;

public interface IDataRequirableViewModel<T> where T : BaseModel
{
    public void LoadData(IEnumerable<T> requredData);
}

public interface IDataRequirableViewModel
{
    public void LoadData(params object[] requredData);
}