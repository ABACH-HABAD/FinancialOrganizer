namespace FinancialOrganizer.Application.Abstractions.ViewModels;

public interface IDataDialogViewModelMap
{
    public Dictionary<Type, Type> ViewModelsMap { get; }
}
