using FinancialOrganizer.Application.Abstractions.Services;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class ConsumptionTypeDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<ConsumptionTypeModel>, IUpdateViewModel<ConsumptionTypeModel>
{
    private readonly IMessageService _messageService;

    private int _updateConsumptionTypeId;
    private bool _dialogResult;

    private string _consumptionTypeName = string.Empty;

    public ICommand AcceptCommand { get; }
    public ICommand DenyCommand { get; }

    public bool DialogResult
    {
        get => _dialogResult;
        set
        {
            _dialogResult = value;
            DialogComplete?.Invoke(this, EventArgs.Empty);
        }
    }

    public string ConsumptionTypeName
    {
        get => _consumptionTypeName;
        set
        {
            ChangeProperty(ref _consumptionTypeName, value);
        }
    }

    public event EventHandler? DialogComplete;

    public ConsumptionTypeModel Data => new()
    {
        Id = _updateConsumptionTypeId,
        Name = ConsumptionTypeName
    };

    public ConsumptionTypeDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(ConsumptionTypeModel data)
    {
        _updateConsumptionTypeId = data.Id;
        ConsumptionTypeName = data.Name;
    }

    public void Accept()
    {
        if (ConsumptionTypeName == string.Empty || ConsumptionTypeName == null)
        {
            _messageService.ShowErrorMessage("Укажите название типа расходов");
            return;
        }

        DialogResult = true;
    }

    public void Deny()
    {
        DialogResult = false;
    }
}