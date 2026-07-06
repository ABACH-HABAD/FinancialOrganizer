using FinancialOrganizer.Application.Abstractions.Services;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class ProductCategoryDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<ProductCategoryModel>, IUpdateViewModel<ProductCategoryModel>
{
    private readonly IMessageService _messageService;

    private int _updateProductCategoryId;
    private bool _dialogResult;

    private string _productCategoryName = string.Empty;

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

    public string ProductCategoryName
    {
        get => _productCategoryName;
        set
        {
            ChangeProperty(ref _productCategoryName, value);
        }
    }

    public event EventHandler? DialogComplete;

    public ProductCategoryModel Data => new()
    {
        Id = _updateProductCategoryId,
        Name = ProductCategoryName
    };

    public ProductCategoryDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(ProductCategoryModel data)
    {
        _updateProductCategoryId = data.Id;
        ProductCategoryName = data.Name;
    }

    public void Accept()
    {
        if (ProductCategoryName == string.Empty || ProductCategoryName == null)
        {
            _messageService.ShowErrorMessage("Укажите название категории");
            return;
        }

        DialogResult = true;
    }

    public void Deny()
    {
        DialogResult = false;
    }
}