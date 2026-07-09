using System.Collections.ObjectModel;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;
using FinancialOrganizer.Application.ViewModels.Base.DataRequests;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class TransactionDialogViewModel :
BaseDataViewModel,
IDialogViewModel,
IUpdateViewModel<BaseTransactionModel>,
IDataViewModel<BaseTransactionModel>,
IDataRequirableViewModel,
IDataRequirableViewModel<PaymentTypeModel>,
IDataRequirableViewModel<IncomeSourceModel>,
IDataRequirableViewModel<ConsumptionTypeModel>
{
    public enum TransactionType
    {
        Income,
        Consumption
    }

    private TransactionType _transactionType;

    private int _updateTransactionId;
    private bool _dialogResult;

    private DateTime? _time;
    private double _price;
    private double? _count;

    private PaymentTypeModel _selectedPaymentType = null!;
    private IncomeSourceModel? _selectedIncomeSource = null!;
    private ConsumptionTypeModel? _selectedConsumptionType = null!;
    private ProductModel? _selectedProduct = null!;

    private ObservableCollection<StoreModel> Stores { get; } = [];
    private ObservableCollection<ProductCategoryModel> ProductCategories { get; } = [];
    private ObservableCollection<RegionModel> Regions { get; } = [];

    public ObservableCollection<PaymentTypeModel> PaymentTypes { get; } = [];
    public ObservableCollection<IncomeSourceModel> IncomeSources { get; } = [];
    public ObservableCollection<ConsumptionTypeModel> ConsumptionTypes { get; } = [];

    public bool CanChangeMode => _updateTransactionId == 0;
    public bool IncomeMode
    {
        get => _transactionType == TransactionType.Income;
        set
        {
            if (value) _transactionType = TransactionType.Income;
        }
    }
    public bool ConsumptionMode
    {
        get => _transactionType == TransactionType.Consumption;
        set
        {
            if (value) _transactionType = TransactionType.Consumption;
        }
    }

    private bool _isAddingProduct;
    private bool _isUpdateingProduct;

    public ICommand LoadProductCommand;

    public ICommand ProductCommand { get; }
    public ICommand AddProductCommand { get; }
    public ICommand UpdateProductCommand { get; }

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

    public double Price
    {
        get => _price;
        set
        {
            ChangeProperty(ref _price, value);
        }
    }

    public DateTime? Time
    {
        get => _time;
        set
        {
            ChangeProperty(ref _time, value);
        }
    }

    public double? Count
    {
        get => _count;
        set
        {
            ChangeProperty(ref _count, value);
        }
    }

    public PaymentTypeModel SelectedPaymentType
    {
        get => _selectedPaymentType;
        set
        {
            ChangeProperty(ref _selectedPaymentType, value);
        }
    }

    public IncomeSourceModel? SelectedIncomeSource
    {
        get => _selectedIncomeSource;
        set
        {
            ChangeProperty(ref _selectedIncomeSource, value);
        }
    }

    public ConsumptionTypeModel? SelectedConsumptionType
    {
        get => _selectedConsumptionType;
        set
        {
            ChangeProperty(ref _selectedConsumptionType, value);
        }
    }

    public ProductModel? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            ChangeProperty(ref _selectedProduct, value);
        }
    }

    public string ProductButtonMode => SelectedProduct == null ? "Создание продукта" : "Редактирование продукта";


    public bool IsAddingProduct
    {
        get => _isAddingProduct;
        set
        {
            ChangeProperty(ref _isAddingProduct, value);
        }
    }

    public bool IsUpdateingProduct
    {
        get => _isUpdateingProduct;
        set
        {
            ChangeProperty(ref _isUpdateingProduct, value);
        }
    }

    public BaseTransactionModel Data
    {
        get
        {
            return _transactionType switch
            {
                TransactionType.Consumption => new ConsumptionModel
                {
                    Id = _updateTransactionId,
                    Price = Price,
                    Time = Time ?? DateTime.Now,
                    PaymentType = SelectedPaymentType,
                    ConsumptionType = SelectedConsumptionType!,
                    Count = (double)Count!,
                    Product = SelectedProduct!

                },
                TransactionType.Income => new IncomeModel
                {
                    Id = _updateTransactionId,
                    Price = Price,
                    Time = Time ?? DateTime.Now,
                    PaymentType = SelectedPaymentType,
                    IncomeSource = SelectedIncomeSource!,
                },
                _ => throw new Exception("Небыл указан тип транзакции"),
            };
        }
    }

    public event EventHandler? DialogComplete;

    public TransactionDialogViewModel
    (
        IMessageService messageService,
        IScopeService scope,
        IDialogService dialog,
        IResultMessageService resultMessageService
    ) : base(scope, messageService, dialog, resultMessageService)
    {
        LoadProductCommand = new AsyncRelayCommand(LoadProductAsync);

        ProductCommand = new AsyncRelayCommand(ProductAsync);
        AddProductCommand = new AsyncRelayCommand(AddProductAsync, CanAddProduct);
        UpdateProductCommand = new AsyncRelayCommand(UpdateProductAsync, CanUpdateProduct);

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(BaseTransactionModel data)
    {
        _updateTransactionId = data.Id;

        Price = data.Price;
        Time = data.Time;

        foreach (PaymentTypeModel model in PaymentTypes)
        {
            if (model.Id == data.PaymentType.Id)
            {
                SelectedPaymentType = model;
                break;
            }
        }

        if (data is IncomeModel income)
        {
            _transactionType = TransactionType.Income;

            foreach (IncomeSourceModel model in IncomeSources)
            {
                if (model.Id == income.IncomeSource.Id)
                {
                    SelectedIncomeSource = model;
                    break;
                }
            }
        }
        else if (data is ConsumptionModel consumption)
        {
            _transactionType = TransactionType.Consumption;

            foreach (ConsumptionTypeModel model in ConsumptionTypes)
            {
                if (model.Id == consumption.ConsumptionType.Id)
                {
                    SelectedConsumptionType = model;
                    break;
                }
            }
        }
        else throw new Exception("Невозможно установить тип");
    }

    public void LoadData(params object[] requredData)
    {
        foreach (object item in requredData)
        {
            if (item is IEnumerable<PaymentTypeModel> paymenTypes) LoadData(paymenTypes);
            else if (item is IEnumerable<IncomeSourceModel> incomeSources) LoadData(incomeSources);
            else if (item is IEnumerable<ConsumptionTypeModel> consumptionTypes) LoadData(consumptionTypes);
            else if (item is IEnumerable<ProductCategoryModel> productCategories) LoadData(productCategories);
            else if (item is IEnumerable<StoreModel> stores) LoadData(stores);
            else if (item is IEnumerable<RegionModel> regions) LoadData(regions);
        }
    }

    public void LoadData(IEnumerable<PaymentTypeModel> requredData)
    {
        PaymentTypes.Clear();
        foreach (PaymentTypeModel model in requredData)
        {
            PaymentTypes.Add(model);
        }
    }

    public void LoadData(IEnumerable<IncomeSourceModel> requredData)
    {
        IncomeSources.Clear();
        foreach (IncomeSourceModel model in requredData)
        {
            IncomeSources.Add(model);
        }
    }

    public void LoadData(IEnumerable<ConsumptionTypeModel> requredData)
    {
        ConsumptionTypes.Clear();
        foreach (ConsumptionTypeModel model in requredData)
        {
            ConsumptionTypes.Add(model);
        }
    }

    public void LoadData(IEnumerable<ProductCategoryModel> requredData)
    {
        ProductCategories.Clear();
        foreach (ProductCategoryModel model in requredData)
        {
            ProductCategories.Add(model);
        }
    }

    public void LoadData(IEnumerable<RegionModel> requredData)
    {
        Regions.Clear();
        foreach (RegionModel model in requredData)
        {
            Regions.Add(model);
        }
    }

    public void LoadData(IEnumerable<StoreModel> requredData)
    {
        Stores.Clear();
        foreach (StoreModel model in requredData)
        {
            Stores.Add(model);
        }
    }

    private async Task LoadProductAsync()
    {
        ObservableCollection<ProductModel> temp = [];
        await LoadDataAsync<IProductService, ProductModel>(new LoadDataRequest<ProductModel>(temp));
        SelectedProduct = temp[0];
    }

    private async Task ProductAsync()
    {
        if (SelectedProduct != null) UpdateProductCommand.Execute(null);
        else AddProductCommand.Execute(null);
    }

    private async Task AddProductAsync()
    {
        IsAddingProduct = true;
        await AddDataAsync<IProductService, ProductDialogViewModel, ProductModel>(new CreateDataRequest
        (
            DialogTitle: "Выбор продукта",
            DataReloadCommand: LoadProductCommand,
            RequredData: [Regions, ProductCategories]
        ));
        IsAddingProduct = false;
    }

    private async Task UpdateProductAsync()
    {
        IsUpdateingProduct = true;
        await UpdateDataAsync<IProductService, ProductDialogViewModel, ProductModel>(new UpdateDataRequest<ProductModel>
        (
            DialogTitle: "Изменение продукта",
            Data: SelectedProduct!,
            DataReloadCommand: LoadProductCommand,
            RequredData: [Regions, ProductCategories]
        ));
        IsUpdateingProduct = false;
    }

    private void Accept()
    {
        if (Price <= 0)
        {
            _messageService.ShowErrorMessage("Сумма должна быть больше нуля");
            return;
        }

        if (SelectedPaymentType == null)
        {
            _messageService.ShowErrorMessage("Укажите тип оплаты");
            return;
        }

        switch (_transactionType)
        {
            case TransactionType.Income:
                if (SelectedIncomeSource == null)
                {
                    _messageService.ShowErrorMessage("Укажите источник дохода");
                    return;
                }
                break;
            case TransactionType.Consumption:
                if (SelectedConsumptionType == null)
                {
                    _messageService.ShowErrorMessage("Укажите тип расхода");
                    return;
                }
                if (Count == null || Count <= 0)
                {
                    _messageService.ShowErrorMessage("Количество должно быть больше 0");
                    return;
                }
                if (SelectedProduct == null)
                {
                    _messageService.ShowErrorMessage("Укажите продукт");
                    return;
                }
                break;
            default:
                _messageService.ShowErrorMessage("Укажите тип операции: доход или расход");
                return;
        }

        DialogResult = true;
    }

    private void Deny()
    {
        DialogResult = false;
    }

    private bool CanAddProduct() => !_isAddingProduct && SelectedProduct == null;
    private bool CanUpdateProduct() => !_isUpdateingProduct && SelectedProduct != null;
}