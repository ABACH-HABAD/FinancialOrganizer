using FinancialOrganizer.Application.Abstractions.Services;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class ProductTypeDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<ProductTypeModel>, IUpdateViewModel<ProductTypeModel>
{
    private readonly IMessageService _messageService;

    private int _updateProductTypeId;
    private bool _dialogResult;

    private string _productTypeName = string.Empty;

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

    public string ProductTypeName
    {
        get => _productTypeName;
        set
        {
            ChangeProperty(ref _productTypeName, value);
        }
    }

    public event EventHandler? DialogComplete;

    public ProductTypeModel Data => new()
    {
        Id = _updateProductTypeId,
        Name = ProductTypeName
    };

    public ProductTypeDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(ProductTypeModel data)
    {
        _updateProductTypeId = data.Id;
        ProductTypeName = data.Name;
    }

    public void Accept()
    {
        if (ProductTypeName == string.Empty || ProductTypeName == null)
        {
            _messageService.ShowErrorMessage("Укажите название типа продукта");
            return;
        }

        DialogResult = true;
    }

    public void Deny()
    {
        DialogResult = false;
    }
}