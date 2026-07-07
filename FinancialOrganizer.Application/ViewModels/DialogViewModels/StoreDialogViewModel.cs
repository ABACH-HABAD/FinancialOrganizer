using System.Collections.ObjectModel;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class StoreDialogViewModel :
BaseViewModel,
IDialogViewModel,
IDataViewModel<StoreModel>,
IUpdateViewModel<StoreModel>,
IDataRequirableViewModel,
IDataRequirableViewModel<RegionModel>,
IDataRequirableViewModel<OrganizationModel>
{
    private readonly IMessageService _messageService;

    private int _updateStoreId;
    private bool _dialogResult;
    private string _address = string.Empty;

    private RegionModel? _selectedRegion;
    private OrganizationModel _selectedOrganization = null!;

    public ObservableCollection<RegionModel> Regions { get; } = [];
    public ObservableCollection<OrganizationModel> Organizations { get; } = [];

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

    public string Address
    {
        get => _address;
        set
        {
            ChangeProperty(ref _address, value);
        }
    }

    public RegionModel? SelectedRegion
    {
        get => _selectedRegion;
        set
        {
            ChangeProperty(ref _selectedRegion, value);
        }
    }

    public OrganizationModel SelectedOrganization
    {
        get => _selectedOrganization;
        set
        {
            ChangeProperty(ref _selectedOrganization, value);
        }
    }

    public StoreModel Data => new()
    {
        Id = _updateStoreId,
        Address = (Address == string.Empty || Address == null ? null : Address),
        Organization = SelectedOrganization,
        Region = SelectedRegion
    };

    public event EventHandler? DialogComplete;

    public StoreDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(StoreModel data)
    {
        _updateStoreId = data.Id;

        Address = data.Address ?? string.Empty;

        foreach (OrganizationModel model in Organizations)
        {
            if (model.Id == data.Organization?.Id)
            {
                SelectedOrganization = model;
                break;
            }
        }

        foreach (RegionModel model in Regions)
        {
            if (model.Id == data.Region?.Id)
            {
                SelectedRegion = model;
                break;
            }
        }
    }

    public void LoadData(params object[] requredData)
    {
        foreach (object item in requredData)
        {
            if (item is IEnumerable<RegionModel> regions) LoadData(regions);
            if (item is IEnumerable<OrganizationModel> organizations) LoadData(organizations);
        }
    }

    public void LoadData(IEnumerable<RegionModel> data)
    {
        Regions.Clear();
        foreach (RegionModel model in data)
        {
            Regions.Add(model);
        }
    }

    public void LoadData(IEnumerable<OrganizationModel> data)
    {
        Organizations.Clear();
        foreach (OrganizationModel model in data)
        {
            Organizations.Add(model);
        }
    }

    private void Accept()
    {
        if (SelectedOrganization == null)
        {
            _messageService.ShowErrorMessage("Укажите организацию", "Ошибка");
            return;
        }

        if (SelectedRegion == null)
        {
            _messageService.ShowErrorMessage("Укажите регион", "Ошибка");
            return;
        }

        DialogResult = true;
    }

    private void Deny()
    {
        Address = string.Empty;
        DialogResult = false;
    }
}