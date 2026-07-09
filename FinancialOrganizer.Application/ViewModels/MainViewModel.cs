using System.Collections.ObjectModel;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;
using FinancialOrganizer.Application.ViewModels.Base.DataRequests;
using FinancialOrganizer.Application.ViewModels.DialogViewModels;

namespace FinancialOrganizer.Application.ViewModels;

public class MainViewModel : BaseDataViewModel
{
    public ObservableCollection<BaseTransactionModel> Transactions { get; } = [];
    public ObservableCollection<ConsumptionTypeModel> ConsumptionTypes { get; } = [];
    public ObservableCollection<ProductCategoryModel> ProductCategories { get; } = [];
    public ObservableCollection<ProductTypeModel> ProductTypes { get; } = [];
    public ObservableCollection<RegionModel> Regions { get; } = [];
    public ObservableCollection<OrganizationModel> Organizations { get; } = [];
    public ObservableCollection<IncomeSourceModel> IncomeSources { get; } = [];
    public ObservableCollection<PaymentTypeModel> PaymentTypes { get; } = [];

    //Transaction
    private bool _isAddingTransaction;
    public bool IsAddingTransaction
    {
        get => _isAddingTransaction;
        set
        {
            ChangeProperty(ref _isAddingTransaction, value);
        }
    }

    private bool _isUpdatingTransaction;
    public bool IsUpdatingTransaction
    {
        get => _isUpdatingTransaction;
        set
        {
            ChangeProperty(ref _isUpdatingTransaction, value);
        }
    }

    private bool _isDeletingTransaction;
    public bool IsDeletingTransaction
    {
        get => _isDeletingTransaction;
        set
        {
            ChangeProperty(ref _isDeletingTransaction, value);
        }
    }

    //ConsumptionType
    private bool _isAddingConsumptionType;
    public bool IsAddingConsumptionType
    {
        get => _isAddingConsumptionType;
        set
        {
            ChangeProperty(ref _isAddingConsumptionType, value);
        }
    }

    private bool _isUpdatingConsumptionType;
    public bool IsUpdatingConsumptionType
    {
        get => _isUpdatingConsumptionType;
        set
        {
            ChangeProperty(ref _isUpdatingConsumptionType, value);
        }
    }

    private bool _isDeletingConsumptionType;
    public bool IsDeletingConsumptionType
    {
        get => _isDeletingConsumptionType;
        set
        {
            ChangeProperty(ref _isDeletingConsumptionType, value);
        }
    }

    //ProductCategory
    private bool _isAddingProductCategory;
    public bool IsAddingProductCategory
    {
        get => _isAddingProductCategory;
        set
        {
            ChangeProperty(ref _isAddingProductCategory, value);
        }
    }

    private bool _isUpdatingProductCategory;
    public bool IsUpdatingProductCategory
    {
        get => _isUpdatingProductCategory;
        set
        {
            ChangeProperty(ref _isUpdatingProductCategory, value);
        }
    }

    private bool _isDeletingProductCategory;
    public bool IsDeletingProductCategory
    {
        get => _isDeletingProductCategory;
        set
        {
            ChangeProperty(ref _isDeletingProductCategory, value);
        }
    }

    //ProductType
    private bool _isAddingProductType;
    public bool IsAddingProductType
    {
        get => _isAddingProductType;
        set
        {
            ChangeProperty(ref _isAddingProductType, value);
        }
    }

    private bool _isUpdatingProductType;
    public bool IsUpdatingProductType
    {
        get => _isUpdatingProductType;
        set
        {
            ChangeProperty(ref _isUpdatingProductType, value);
        }
    }

    private bool _isDeletingProductType;
    public bool IsDeletingProductType
    {
        get => _isDeletingProductType;
        set
        {
            ChangeProperty(ref _isDeletingProductType, value);
        }
    }

    //Region
    private bool _isAddingRegion;
    public bool IsAddingRegion
    {
        get => _isAddingRegion;
        set
        {
            ChangeProperty(ref _isAddingRegion, value);
        }
    }

    private bool _isUpdatingRegion;
    public bool IsUpdatingRegion
    {
        get => _isUpdatingRegion;
        set
        {
            ChangeProperty(ref _isUpdatingRegion, value);
        }
    }

    private bool _isDeletingRegion;
    public bool IsDeletingRegion
    {
        get => _isDeletingRegion;
        set
        {
            ChangeProperty(ref _isDeletingRegion, value);
        }
    }

    //Store
    private bool _isAddingStore;
    public bool IsAddingStore
    {
        get => _isAddingStore;
        set
        {
            ChangeProperty(ref _isAddingStore, value);
        }
    }

    private bool _isUpdatingStore;
    public bool IsUpdatingStore
    {
        get => _isUpdatingStore;
        set
        {
            ChangeProperty(ref _isUpdatingStore, value);
        }
    }

    private bool _isDeletingStore;
    public bool IsDeletingStore
    {
        get => _isDeletingStore;
        set
        {
            ChangeProperty(ref _isDeletingStore, value);
        }
    }

    //Organization
    private bool _isAddingOrganization;
    public bool IsAddingOrganization
    {
        get => _isAddingOrganization;
        set
        {
            ChangeProperty(ref _isAddingOrganization, value);
        }
    }

    private bool _isUpdatingOrganization;
    public bool IsUpdatingOrganization
    {
        get => _isUpdatingOrganization;
        set
        {
            ChangeProperty(ref _isUpdatingOrganization, value);
        }
    }

    private bool _isDeletingOrganization;
    public bool IsDeletingOrganization
    {
        get => _isDeletingOrganization;
        set
        {
            ChangeProperty(ref _isDeletingOrganization, value);
        }
    }

    //IncomeSource
    private bool _isAddingIncomeSource;
    public bool IsAddingIncomeSource
    {
        get => _isAddingIncomeSource;
        set
        {
            ChangeProperty(ref _isAddingIncomeSource, value);
        }
    }

    private bool _isUpdatingIncomeSource;
    public bool IsUpdatingIncomeSource
    {
        get => _isUpdatingIncomeSource;
        set
        {
            ChangeProperty(ref _isUpdatingIncomeSource, value);
        }
    }

    private bool _isDeletingIncomeSource;
    public bool IsDeletingIncomeSource
    {
        get => _isDeletingIncomeSource;
        set
        {
            ChangeProperty(ref _isDeletingIncomeSource, value);
        }
    }

    //PaymentType
    private bool _isAddingPaymentType;
    public bool IsAddingPaymentType
    {
        get => _isAddingPaymentType;
        set
        {
            ChangeProperty(ref _isAddingPaymentType, value);
        }
    }

    private bool _isUpdatingPaymentType;
    public bool IsUpdatingPaymentType
    {
        get => _isUpdatingPaymentType;
        set
        {
            ChangeProperty(ref _isUpdatingPaymentType, value);
        }
    }

    private bool _isDeletingPaymentType;
    public bool IsDeletingPaymentType
    {
        get => _isDeletingPaymentType;
        set
        {
            ChangeProperty(ref _isDeletingPaymentType, value);
        }
    }

    //Loaders
    public ICommand LoadTransactionsCommand { get; }
    public ICommand LoadConsumptionTypesCommand { get; }
    public ICommand LoadProductCategoriesCommand { get; }
    public ICommand LoadRegionsCommand { get; }
    public ICommand LoadOrganizationsCommand { get; }
    public ICommand LoadIncomeSourcesCommand { get; }
    public ICommand LoadPaymentTypesCommand { get; }

    //Transaction
    public ICommand ShowStatisticsCommand { get; }
    public ICommand AddTransactionCommand { get; }
    public ICommand UpdateTransactionCommand { get; }
    public ICommand DeleteTransactionCommand { get; }

    //ConsumptionType
    public ICommand AddConsumptionTypeCommand { get; }
    public ICommand UpdateConsumptionTypeCommand { get; }
    public ICommand DeleteConsumptionTypeCommand { get; }

    //ProductCategory
    public ICommand AddProductCategoryCommand { get; }
    public ICommand UpdateProductCategoryCommand { get; }
    public ICommand DeleteProductCategoryCommand { get; }

    //ProductType
    public ICommand AddProductTypeCommand { get; }
    public ICommand UpdateProductTypeCommand { get; }
    public ICommand DeleteProductTypeCommand { get; }

    //Region
    public ICommand AddRegionCommand { get; }
    public ICommand UpdateRegionCommand { get; }
    public ICommand DeleteRegionCommand { get; }

    //Organization
    public ICommand AddOrganizationCommand { get; }
    public ICommand UpdateOrganizationCommand { get; }
    public ICommand DeleteOrganizationCommand { get; }

    //Store
    public ICommand AddStoreCommand { get; }
    public ICommand UpdateStoreCommand { get; }
    public ICommand DeleteStoreCommand { get; }

    //IncomeSource
    public ICommand AddIncomeSourceCommand { get; }
    public ICommand UpdateIncomeSourceCommand { get; }
    public ICommand DeleteIncomeSourceCommand { get; }

    //PaymentType
    public ICommand AddPaymentTypeCommand { get; }
    public ICommand UpdatePaymentTypeCommand { get; }
    public ICommand DeletePaymentTypeCommand { get; }

    public MainViewModel
    (
        IScopeService scopeService,
        IMessageService messageService,
        IDialogService dialogService,
        IResultMessageService resultMessageService
    ) : base
    (
        scopeService,
        messageService,
        dialogService,
        resultMessageService
    )
    {
        //Loads
        LoadTransactionsCommand = new AsyncRelayCommand(LoadTransactionsAsync);
        LoadConsumptionTypesCommand = new AsyncRelayCommand(LoadConsumptionTypesAsync);
        LoadProductCategoriesCommand = new AsyncRelayCommand(LoadProductCategoriesAsync);
        LoadRegionsCommand = new AsyncRelayCommand(LoadRegionsAsync);
        LoadOrganizationsCommand = new AsyncRelayCommand(LoadOrganizationAsync);
        LoadIncomeSourcesCommand = new AsyncRelayCommand(LoadIncomeSourcesAsync);
        LoadPaymentTypesCommand = new AsyncRelayCommand(LoadPayTypesAsync);

        ShowStatisticsCommand = new AsyncRelayCommand(ShowStatisticsAsync);
        AddTransactionCommand = new AsyncRelayCommand(AddTransactionAsync, CanAddTransaction);
        UpdateTransactionCommand = new AsyncRelayCommand<BaseTransactionModel>(UpdateTransactionAsync, CanUpdateTransaction);
        DeleteTransactionCommand = new AsyncRelayCommand<BaseTransactionModel>(DeleteTransactionAsync, CanDeleteTransaction);

        AddConsumptionTypeCommand = new AsyncRelayCommand(AddConsumptionTypeAsync, CanAddConsumptionType);
        UpdateConsumptionTypeCommand = new AsyncRelayCommand<ConsumptionTypeModel>(UpdateConsumptionTypeAsync, CanUpdateConsumptionType);
        DeleteConsumptionTypeCommand = new AsyncRelayCommand<ConsumptionTypeModel>(DeleteConsumptionTypeAsync, CanDeleteConsuptionType);

        AddProductCategoryCommand = new AsyncRelayCommand(AddProductCategoryAsync, CanAddProductCategory);
        UpdateProductCategoryCommand = new AsyncRelayCommand<ProductCategoryModel>(UpdateProductCategotyAsync, CanUpdateProductCategory);
        DeleteProductCategoryCommand = new AsyncRelayCommand<ProductCategoryModel>(DeleteProductCategotyAsync, CanDeleteProductCategory);

        AddProductTypeCommand = new AsyncRelayCommand<ProductCategoryModel>(AddProductTypesAsync, CanAddProductType);
        UpdateProductTypeCommand = new AsyncRelayCommand<ProductTypeModel>(UpdateProductTypeAsync, CanUpdateProductType);
        DeleteProductTypeCommand = new AsyncRelayCommand<ProductTypeModel>(DeleteProductTypeAsync, CanDeleteProductType);

        AddRegionCommand = new AsyncRelayCommand(AddRegionAsync, CanAddRegion);
        UpdateRegionCommand = new AsyncRelayCommand<RegionModel>(UpdateRegionAsync, CanUpdateRegion);
        DeleteRegionCommand = new AsyncRelayCommand<RegionModel>(DeleteRegionAsync, CanDeleteRegion);

        AddOrganizationCommand = new AsyncRelayCommand(AddOrganizationAsync, CanAddOrganization);
        UpdateOrganizationCommand = new AsyncRelayCommand<OrganizationModel>(UpdateOrganizationAsync, CanUpdateOrganization);
        DeleteOrganizationCommand = new AsyncRelayCommand<OrganizationModel>(DeleteOrganizationAsync, CanDeleteOrganization);

        AddStoreCommand = new AsyncRelayCommand<RegionModel>(AddStoreAsync, CanAddStore);
        UpdateStoreCommand = new AsyncRelayCommand<StoreModel>(UpdateStoreAsync, CanUpdateStore);
        DeleteStoreCommand = new AsyncRelayCommand<StoreModel>(DeleteStoreAsync, CanDeleteStore);

        AddIncomeSourceCommand = new AsyncRelayCommand(AddIncomeSourceAsync, CanAddIncomeSource);
        UpdateIncomeSourceCommand = new AsyncRelayCommand<IncomeSourceModel>(UpdateIncomeSourceAsync, CanUpdateIncomeSource);
        DeleteIncomeSourceCommand = new AsyncRelayCommand<IncomeSourceModel>(DeleteIncomeSourceAsync, CanDeleteIncomeSource);

        AddPaymentTypeCommand = new AsyncRelayCommand(AddPayTypeAsync, CanAddPaymentType);
        UpdatePaymentTypeCommand = new AsyncRelayCommand<PaymentTypeModel>(UpdatePaymentTypeAsync, CanUpdatePaymentType);
        DeletePaymentTypeCommand = new AsyncRelayCommand<PaymentTypeModel>(DeletePaymentTypeAsync, CanDeletePaymentType);

        //ExecuteLoads
        LoadTransactionsCommand.Execute(null);
        LoadConsumptionTypesCommand.Execute(null);
        LoadProductCategoriesCommand.Execute(null);
        LoadRegionsCommand.Execute(null);
        LoadOrganizationsCommand.Execute(null);
        LoadIncomeSourcesCommand.Execute(null);
        LoadPaymentTypesCommand.Execute(null);
    }

    //Транзакции
    public async Task LoadTransactionsAsync()
    {
        await LoadDataAsync<ITransactionService, BaseTransactionModel>(new LoadDataRequest<BaseTransactionModel>(Transactions));
    }

    public async Task ShowStatisticsAsync()
    {

    }

    private async Task AddTransactionAsync()
    {
        IsAddingTransaction = true;
        await AddDataAsync<ITransactionService, TransactionDialogViewModel, BaseTransactionModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление финансовой опреации",
            DataReloadCommand: LoadTransactionsCommand,
            RequredData: [PaymentTypes, IncomeSources, ConsumptionTypes, ProductCategories, Regions]
        ));
        IsAddingTransaction = false;
    }

    private async Task UpdateTransactionAsync(BaseTransactionModel transaction)
    {
        IsUpdatingTransaction = true;
        await UpdateDataAsync<ITransactionService, TransactionDialogViewModel, BaseTransactionModel>(new UpdateDataRequest<BaseTransactionModel>
        (
            DialogTitle: $"Редактирование {transaction.DisplayType}а {transaction}",
            Data: transaction,
            DataReloadCommand: LoadTransactionsCommand,
            RequredData: [PaymentTypes, IncomeSources, ConsumptionTypes, ProductCategories, Regions]
        ));
        IsUpdatingTransaction = false;
    }

    private async Task DeleteTransactionAsync(BaseTransactionModel transaction)
    {
        IsDeletingTransaction = true;
        await DeleteDataAsync<ITransactionService, BaseTransactionModel>(new DeleteDataRequest<BaseTransactionModel>
        (
            Title: $"Удаление {transaction.DisplayType}а {transaction}",
            Message: $"Вы уверены что хотите удалить {transaction.DisplayType} {transaction}?",
            Data: transaction,
            DataReloadCommand: LoadTransactionsCommand
        ));
        IsDeletingTransaction = false;
    }


    //Типы оплаты
    public async Task LoadConsumptionTypesAsync()
    {
        await LoadDataAsync<IConsumptionTypeService, ConsumptionTypeModel>(new LoadDataRequest<ConsumptionTypeModel>(ConsumptionTypes));
    }

    private async Task AddConsumptionTypeAsync()
    {
        IsAddingConsumptionType = true;
        await AddDataAsync<IConsumptionTypeService, ConsumptionTypeDialogViewModel, ConsumptionTypeModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление типа расходов",
            DataReloadCommand: LoadConsumptionTypesCommand
        ));
        IsAddingConsumptionType = false;
    }

    private async Task UpdateConsumptionTypeAsync(ConsumptionTypeModel consumptionType)
    {
        IsUpdatingConsumptionType = true;
        await UpdateDataAsync<IConsumptionTypeService, ConsumptionTypeDialogViewModel, ConsumptionTypeModel>(new UpdateDataRequest<ConsumptionTypeModel>
        (
            DialogTitle: $"Редактирование типа расходов {consumptionType.Name}",
            Data: consumptionType,
            DataReloadCommand: LoadConsumptionTypesCommand
        ));
        IsUpdatingConsumptionType = false;
    }

    private async Task DeleteConsumptionTypeAsync(ConsumptionTypeModel consumptionType)
    {
        IsDeletingConsumptionType = true;
        await DeleteDataAsync<IConsumptionTypeService, ConsumptionTypeModel>(new DeleteDataRequest<ConsumptionTypeModel>
        (
            Title: $"Удаление типа расходов {consumptionType.Name}",
            Message: $"Вы уверены что хотите удалить тип расходов {consumptionType.Name}?",
            Data: consumptionType,
            DataReloadCommand: LoadConsumptionTypesCommand
        ));
        IsDeletingConsumptionType = false;
    }

    //Типы продуктов
    private async Task AddProductTypesAsync(ProductCategoryModel productCategoryModel)
    {
        IsAddingProductType = true;
        await AddDataAsync<IProductTypeService, ProductTypeDialogViewModel, ProductTypeModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление типа продуктов",
            DataReloadCommand: LoadProductCategoriesCommand,
            RequredData: [productCategoryModel]
        ));
        IsAddingProductType = false;
    }

    private async Task UpdateProductTypeAsync(ProductTypeModel productType)
    {
        IsUpdatingProductType = true;
        await UpdateDataAsync<IProductTypeService, ProductTypeDialogViewModel, ProductTypeModel>(new UpdateDataRequest<ProductTypeModel>
        (
            DialogTitle: $"Редактирование типа продуктов {productType.Name}",
            Data: productType,
            DataReloadCommand: LoadProductCategoriesCommand
        ));
        IsUpdatingProductType = false;
    }

    private async Task DeleteProductTypeAsync(ProductTypeModel productType)
    {
        IsDeletingProductType = true;
        await DeleteDataAsync<IProductTypeService, ProductTypeModel>(new DeleteDataRequest<ProductTypeModel>
        (
            Title: $"Удаление типа продуктов {productType.Name}",
            Message: $"Вы уверены, что хотите удалить тип продуктов {productType.Name}?",
            Data: productType,
            DataReloadCommand: LoadProductCategoriesCommand
        ));
        IsDeletingProductType = false;
    }

    //Категории продуктов
    private async Task LoadProductCategoriesAsync()
    {
        await LoadDataAsync<IProductCategoryService, ProductCategoryModel>(new LoadDataRequest<ProductCategoryModel>(ProductCategories));
    }

    private async Task AddProductCategoryAsync()
    {
        IsAddingProductCategory = true;
        await AddDataAsync<IProductCategoryService, ProductCategoryDialogViewModel, ProductCategoryModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление категории продуктов",
            DataReloadCommand: LoadProductCategoriesCommand
        ));
        IsAddingProductCategory = false;
    }

    private async Task UpdateProductCategotyAsync(ProductCategoryModel productCategory)
    {
        IsUpdatingProductCategory = true;
        await UpdateDataAsync<IProductCategoryService, ProductCategoryDialogViewModel, ProductCategoryModel>(new UpdateDataRequest<ProductCategoryModel>
        (
            DialogTitle: $"Редактирование категории продуктов {productCategory.Name}",
            Data: productCategory,
            DataReloadCommand: LoadProductCategoriesCommand
        ));
        IsUpdatingProductCategory = false;
    }

    private async Task DeleteProductCategotyAsync(ProductCategoryModel productCategory)
    {
        IsDeletingProductCategory = true;
        await DeleteDataAsync<IProductCategoryService, ProductCategoryModel>(new DeleteDataRequest<ProductCategoryModel>
        (
            Title: $"Удаление категории продуктов {productCategory.Name}",
            Message: $"Вы уверены, что хотите удалить категорию продуктов {productCategory.Name}?",
            Data: productCategory,
            DataReloadCommand: LoadProductCategoriesCommand
        ));
        IsDeletingProductCategory = false;
    }

    //Регионы
    private async Task LoadRegionsAsync()
    {
        await LoadDataAsync<IRegionService, RegionModel>(new LoadDataRequest<RegionModel>(Regions));
    }

    private async Task AddRegionAsync()
    {
        IsAddingRegion = true;
        await AddDataAsync<IRegionService, RegionDialogViewModel, RegionModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление региона",
            DataReloadCommand: LoadRegionsCommand
        ));
        IsAddingRegion = false;
    }

    private async Task UpdateRegionAsync(RegionModel region)
    {
        IsUpdatingRegion = true;
        await UpdateDataAsync<IRegionService, RegionDialogViewModel, RegionModel>(new UpdateDataRequest<RegionModel>
        (
            DialogTitle: $"Редактирование региона {region.Name}",
            Data: region,
            DataReloadCommand: LoadRegionsCommand
        ));
        IsUpdatingRegion = false;
    }

    private async Task DeleteRegionAsync(RegionModel region)
    {
        IsDeletingRegion = true;
        await DeleteDataAsync<IRegionService, RegionModel>(new DeleteDataRequest<RegionModel>
        (
            Title: $"Удаление региона {region.Name}",
            Message: $"Вы уверены, что хотите удалить регион {region.Name}?",
            Data: region,
            DataReloadCommand: LoadRegionsCommand
        ));
        IsDeletingRegion = false;
    }

    //Организации
    private async Task LoadOrganizationAsync()
    {
        await LoadDataAsync<IOrganizationService, OrganizationModel>(new LoadDataRequest<OrganizationModel>(Organizations));
    }

    private async Task AddOrganizationAsync()
    {
        IsAddingOrganization = true;
        await AddDataAsync<IOrganizationService, OrganizationDialogViewModel, OrganizationModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление организации",
            DataReloadCommand: LoadOrganizationsCommand
        ));
        IsAddingOrganization = false;
    }

    private async Task UpdateOrganizationAsync(OrganizationModel organization)
    {
        IsUpdatingOrganization = true;
        await UpdateDataAsync<IOrganizationService, OrganizationDialogViewModel, OrganizationModel>(new UpdateDataRequest<OrganizationModel>
        (
            DialogTitle: $"Редактирование организации {organization}",
            Data: organization,
            DataReloadCommand: LoadOrganizationsCommand
        ));
        IsUpdatingOrganization = false;
    }

    private async Task DeleteOrganizationAsync(OrganizationModel organization)
    {
        IsDeletingOrganization = true;
        await DeleteDataAsync<IOrganizationService, OrganizationModel>(new DeleteDataRequest<OrganizationModel>
        (
            Title: $"Удаление организации {organization.Name}",
            Message: $"Вы уверены, что хотите удалить организацию {organization.Name}?",
            Data: organization,
            DataReloadCommand: LoadOrganizationsCommand
        ));
        IsDeletingOrganization = false;
    }

    //Магазины
    private async Task AddStoreAsync(RegionModel region)
    {
        IsAddingStore = true;
        await AddDataAsync<IStoreService, StoreDialogViewModel, StoreModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление магазина",
            RequredData:
            [
                Organizations,
                region
            ],
            DataReloadCommand: LoadRegionsCommand
        ));
        IsAddingStore = false;
    }

    private async Task UpdateStoreAsync(StoreModel store)
    {
        IsUpdatingStore = true;
        await UpdateDataAsync<IStoreService, StoreDialogViewModel, StoreModel>(new UpdateDataRequest<StoreModel>
        (
            DialogTitle: $"Редактирование магазина {store}",
            Data: store,
            RequredData:
            [
                Organizations,
                Regions
            ],
            DataReloadCommand: LoadRegionsCommand
        ));
        IsUpdatingStore = false;
    }

    private async Task DeleteStoreAsync(StoreModel store)
    {
        IsDeletingStore = true;
        await DeleteDataAsync<IStoreService, StoreModel>(new DeleteDataRequest<StoreModel>
        (
            Title: $"Удаление магазина {store}",
            Message: $"Вы уверены, что хотите удалить магазин {store}?",
            Data: store,
            DataReloadCommand: LoadRegionsCommand
        ));
        IsDeletingStore = false;
    }

    //Источники дохода
    private async Task LoadIncomeSourcesAsync()
    {
        await LoadDataAsync<IIncomeSorcesService, IncomeSourceModel>(new LoadDataRequest<IncomeSourceModel>(IncomeSources));
    }

    private async Task AddIncomeSourceAsync()
    {
        IsAddingPaymentType = true;
        await AddDataAsync<IIncomeSorcesService, IncomeSourceDialogViewModel, IncomeSourceModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление источника дохода",
            DataReloadCommand: LoadIncomeSourcesCommand,
            RequredData: [Organizations]
        ));
        IsAddingPaymentType = false;
    }

    private async Task UpdateIncomeSourceAsync(IncomeSourceModel incomeSource)
    {
        IsUpdatingPaymentType = true;
        await UpdateDataAsync<IIncomeSorcesService, IncomeSourceDialogViewModel, IncomeSourceModel>(new UpdateDataRequest<IncomeSourceModel>
        (
            DialogTitle: $"Редактирование источника дохода {incomeSource.FullName}",
            Data: incomeSource,
            DataReloadCommand: LoadIncomeSourcesCommand,
            RequredData: [Organizations]
        ));
        IsUpdatingPaymentType = false;
    }

    private async Task DeleteIncomeSourceAsync(IncomeSourceModel incomeSource)
    {
        IsDeletingPaymentType = true;
        await DeleteDataAsync<IIncomeSorcesService, IncomeSourceModel>(new DeleteDataRequest<IncomeSourceModel>
        (
            Title: $"Удаление источника дохожа {incomeSource.FullName}",
            Message: $"Вы уверены, что хотите удалить источник дохода {incomeSource.FullName}?",
            Data: incomeSource,
            DataReloadCommand: LoadIncomeSourcesCommand
        ));
        IsDeletingPaymentType = false;
    }

    //Типы оплаты
    private async Task LoadPayTypesAsync()
    {
        await LoadDataAsync<IPaymentTypeService, PaymentTypeModel>(new LoadDataRequest<PaymentTypeModel>(PaymentTypes));
    }

    private async Task AddPayTypeAsync()
    {
        IsAddingPaymentType = true;
        await AddDataAsync<IPaymentTypeService, PaymentTypeDialogViewModel, PaymentTypeModel>(new CreateDataRequest
        (
            DialogTitle: "Добавление типа оплаты",
            DataReloadCommand: LoadPaymentTypesCommand
        ));
        IsAddingPaymentType = false;
    }

    private async Task UpdatePaymentTypeAsync(PaymentTypeModel paymentType)
    {
        IsUpdatingPaymentType = true;
        await UpdateDataAsync<IPaymentTypeService, PaymentTypeDialogViewModel, PaymentTypeModel>(new UpdateDataRequest<PaymentTypeModel>
        (
            DialogTitle: $"Редактирование типы оплаты {paymentType.Name}",
            Data: paymentType,
            DataReloadCommand: LoadPaymentTypesCommand
        ));
        IsUpdatingPaymentType = false;
    }

    private async Task DeletePaymentTypeAsync(PaymentTypeModel paymentType)
    {
        IsDeletingPaymentType = true;
        await DeleteDataAsync<IPaymentTypeService, PaymentTypeModel>(new DeleteDataRequest<PaymentTypeModel>
        (
            Title: $"Удаление типы оплаты {paymentType.Name}",
            Message: $"Вы уверены, что хотите удалить тип оплаты {paymentType.Name}?",
            Data: paymentType,
            DataReloadCommand: LoadPaymentTypesCommand
        ));
        IsDeletingPaymentType = false;
    }

    private bool CanAddTransaction() => !IsAddingConsumptionType;
    private bool CanUpdateTransaction(BaseTransactionModel parametr) => !IsUpdatingTransaction;
    private bool CanDeleteTransaction(BaseTransactionModel parametr) => !IsDeletingTransaction;

    private bool CanAddConsumptionType() => !IsAddingConsumptionType;
    private bool CanUpdateConsumptionType(ConsumptionTypeModel parametr) => !IsUpdatingConsumptionType;
    private bool CanDeleteConsuptionType(ConsumptionTypeModel parametr) => !IsDeletingConsumptionType;

    private bool CanAddProductCategory() => !IsAddingProductCategory;
    private bool CanUpdateProductCategory(ProductCategoryModel parametr) => !IsUpdatingProductCategory;
    private bool CanDeleteProductCategory(ProductCategoryModel parametr) => !IsDeletingProductCategory;

    private bool CanAddProductType(ProductCategoryModel parametr) => !IsAddingProductType;
    private bool CanUpdateProductType(ProductTypeModel parametr) => !IsUpdatingProductType;
    private bool CanDeleteProductType(ProductTypeModel parametr) => !IsDeletingProductType;

    private bool CanAddOrganization() => !IsAddingOrganization;
    private bool CanUpdateOrganization(OrganizationModel parametr) => !IsUpdatingOrganization;
    private bool CanDeleteOrganization(OrganizationModel parametr) => !IsDeletingOrganization;

    private bool CanAddRegion() => !IsAddingRegion;
    private bool CanUpdateRegion(RegionModel parametr) => !IsUpdatingRegion && parametr.Id != 1;
    private bool CanDeleteRegion(RegionModel parametr) => !IsDeletingRegion && parametr.Id != 1;

    private bool CanAddStore(RegionModel parametr) => !IsAddingStore;
    private bool CanUpdateStore(StoreModel parametr) => !IsUpdatingStore;
    private bool CanDeleteStore(StoreModel parametr) => !IsDeletingStore;

    private bool CanAddIncomeSource() => !IsAddingIncomeSource;
    private bool CanUpdateIncomeSource(IncomeSourceModel parametr) => !IsUpdatingIncomeSource;
    private bool CanDeleteIncomeSource(IncomeSourceModel parametr) => !IsDeletingIncomeSource;

    private bool CanAddPaymentType() => !IsAddingPaymentType;
    private bool CanUpdatePaymentType(PaymentTypeModel parametr) => !IsUpdatingPaymentType && parametr.Id != 1;
    private bool CanDeletePaymentType(PaymentTypeModel parametr) => !IsDeletingPaymentType && parametr.Id != 1;
}