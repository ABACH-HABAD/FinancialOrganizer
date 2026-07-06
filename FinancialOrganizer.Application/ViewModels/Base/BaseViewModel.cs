using System.ComponentModel;
using System.Runtime.CompilerServices;
using FinancialOrganizer.Application.Abstractions.ViewModels;

namespace FinancialOrganizer.Application.ViewModels.Base;

public abstract class BaseViewModel : IViewModel
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool ChangeProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}