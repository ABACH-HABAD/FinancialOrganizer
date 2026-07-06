namespace FinancialOrganizer.Application.Abstractions.ViewModels;

public interface IDialogViewModel : IViewModel
{
    public event EventHandler? DialogComplete;
    public bool DialogResult { get; }
}