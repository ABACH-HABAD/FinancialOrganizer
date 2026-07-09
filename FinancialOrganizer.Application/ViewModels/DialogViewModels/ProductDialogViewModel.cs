using System.Collections.ObjectModel;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;
namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class ProductDialogViewModel :
BaseViewModel,
IDialogViewModel,
IUpdateViewModel<ProductModel>,
IDataViewModel<ProductModel>,
IDataRequirableViewModel,
IDataRequirableViewModel<ProductCategoryModel>,
IDataRequirableViewModel<ProductTypeModel>,
IDataRequirableViewModel<RegionModel>,
IDataRequirableViewModel<StoreModel>
{
    private readonly IMessageService _messageService;

    private int _updateProductId;
    private bool _dialogResult;

    private ProductCategoryModel _selectedProductCategory = null!;
    private ProductTypeModel _selectedProductType = null!;
    private RegionModel _selectedRegion = null!;
    private StoreModel _selectedStore = null!;

    public ObservableCollection<ProductCategoryModel> ProductCategories { get; } = [];
    public ObservableCollection<ProductTypeModel> ProductTypes { get; } = [];
    public ObservableCollection<RegionModel> Regions { get; } = [];
    public ObservableCollection<StoreModel> Stores { get; } = [];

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

    public ProductCategoryModel SelectedProductCategory
    {
        get => _selectedProductCategory;
        set
        {
            LoadData(value.ObservableProductTypes);
            ChangeProperty(ref _selectedProductCategory, value);
        }
    }

    public ProductTypeModel SelectedProductType
    {
        get => _selectedProductType;
        set
        {
            ChangeProperty(ref _selectedProductType, value);
        }
    }

    public RegionModel SelectedRegion
    {
        get => _selectedRegion;
        set
        {
            LoadData(value.ObservableStores);
            ChangeProperty(ref _selectedRegion, value);
        }
    }

    public StoreModel SelectedStore
    {
        get => _selectedStore;
        set
        {
            ChangeProperty(ref _selectedStore, value);
        }
    }

    public ProductModel Data =>
    new()
    {
        Id = _updateProductId,
        Store = SelectedStore,
        ProductType = SelectedProductType
    };

    public event EventHandler? DialogComplete;

    public ProductDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(ProductModel data)
    {
        _updateProductId = data.Id;

        foreach (StoreModel model in Stores)
        {
            if (model.Id == data.Store!.Id)
            {
                SelectedStore = model;
                break;
            }
        }

        foreach (ProductTypeModel model in ProductTypes)
        {
            if (model.Id == data.ProductType!.Id)
            {
                SelectedProductType = model;
                break;
            }
        }
    }

    public void LoadData(params object[] requredData)
    {
        foreach (object item in requredData)
        {
            if (item is IEnumerable<ProductCategoryModel> productCategories) LoadData(productCategories);
            else if (item is IEnumerable<ProductTypeModel> types) LoadData(types);
            else if (item is IEnumerable<RegionModel> regions) LoadData(regions);
            else if (item is IEnumerable<StoreModel> stores) LoadData(stores);
        }
    }

    public void LoadData(IEnumerable<ProductCategoryModel> requredData)
    {
        ProductCategories.Clear();
        foreach (ProductCategoryModel category in requredData)
        {
            ProductCategories.Add(category);

        }
    }

    public void LoadData(IEnumerable<ProductTypeModel> requredData)
    {
        ProductTypes.Clear();
        foreach (ProductTypeModel type in requredData)
        {
            ProductTypes.Add(type);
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
        ProductTypes.Clear();
        foreach (StoreModel model in requredData)
        {
            Stores.Add(model);
        }
    }

    private void Accept()
    {
        if (SelectedProductType == null)
        {
            _messageService.ShowErrorMessage("Выберите тип продуктов");
            return;
        }

        if (SelectedStore == null)
        {
            _messageService.ShowErrorMessage("Выберите магазин");
            return;
        }

        DialogResult = true;
    }

    private void Deny()
    {
        DialogResult = false;
    }
}