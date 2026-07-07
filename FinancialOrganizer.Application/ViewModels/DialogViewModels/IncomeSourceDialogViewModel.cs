using FinancialOrganizer.Application.Abstractions.Services;
using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;
using System.Collections.ObjectModel;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class IncomeSourceDialogViewModel :
BaseViewModel,
IDialogViewModel,
IDataViewModel<IncomeSourceModel>,
IUpdateViewModel<IncomeSourceModel>,
IDataRequirableViewModel,
IDataRequirableViewModel<OrganizationModel>
{
    private readonly IMessageService _messageService;

    private int _updateIncomeSourceId;
    private bool _dialogResult;

    private string _incomeSourceDescription = string.Empty;
    private OrganizationModel _selectedOrganization = null!;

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

    public string IncomeSourceDescription
    {
        get => _incomeSourceDescription;
        set
        {
            ChangeProperty(ref _incomeSourceDescription, value);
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

    public event EventHandler? DialogComplete;

    public IncomeSourceModel Data => new()
    {
        Id = _updateIncomeSourceId,
        Description = IncomeSourceDescription,
        Organization = SelectedOrganization
    };

    public IncomeSourceDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(IncomeSourceModel data)
    {
        _updateIncomeSourceId = data.Id;

        IncomeSourceDescription = data.Description;

        foreach (OrganizationModel organization in Organizations)
        {
            if (organization.Id == data.Organization.Id)
            {
                SelectedOrganization = organization;
                break;
            }
        }
    }

    public void LoadData(IEnumerable<OrganizationModel> requredData)
    {
        Organizations.Clear();
        foreach (OrganizationModel organization in requredData)
        {
            Organizations.Add(organization);
        }
    }

    public void LoadData(params object[] requredData)
    {
        foreach (object data in requredData)
        {
            if (data is IEnumerable<OrganizationModel> organizations) LoadData(organizations);
        }
    }

    public void Accept()
    {
        if (IncomeSourceDescription == string.Empty || IncomeSourceDescription == null)
        {
            _messageService.ShowErrorMessage("Укажите описание источника дохода");
            return;
        }

        if (SelectedOrganization == null)
        {
            _messageService.ShowErrorMessage("Укажите организацию");
            return;
        }

        DialogResult = true;
    }

    public void Deny()
    {
        DialogResult = false;
    }
}