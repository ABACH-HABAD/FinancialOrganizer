namespace FinancialOrganizer.Application.Abstractions.ViewModels;

public interface IViewModelViewMap
{
    public Dictionary<Type, Type> ViewsMap { get; }
}