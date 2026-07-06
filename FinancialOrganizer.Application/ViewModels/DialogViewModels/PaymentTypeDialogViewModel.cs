using FinancialOrganizer.Application.Abstractions.Services;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class PaymentTypeDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<PaymentTypeModel>, IUpdateViewModel<PaymentTypeModel>
{
    private readonly IMessageService _messageService;

    private int _updatePaymentTypeId;
    private bool _dialogResult;

    private string _paymentTypeName = string.Empty;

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

    public string PaymentTypeName
    {
        get => _paymentTypeName;
        set
        {
            ChangeProperty(ref _paymentTypeName, value);
        }
    }

    public event EventHandler? DialogComplete;

    public PaymentTypeModel Data => new()
    {
        Id = _updatePaymentTypeId,
        Name = PaymentTypeName
    };

    public PaymentTypeDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(PaymentTypeModel data)
    {
        _updatePaymentTypeId = data.Id;
        PaymentTypeName = data.Name;
    }

    public void Accept()
    {
        if (PaymentTypeName == string.Empty || PaymentTypeName == null)
        {
            _messageService.ShowErrorMessage("Укажите название типа оплаты");
            return;
        }

        DialogResult = true;
    }

    public void Deny()
    {
        DialogResult = false;
    }
}