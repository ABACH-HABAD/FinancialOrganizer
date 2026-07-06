using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class OrganizationDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<OrganizationModel>, IUpdateViewModel<OrganizationModel>
{
    private readonly IMessageService _messageService;

    private bool _dialogResult;
    private int _updateOrganizationId;

    private string _organizationName = string.Empty;
    private string _organizationDescription = string.Empty;

    public event EventHandler? DialogComplete;

    public string OrganizationName
    {
        get => _organizationName;
        set
        {
            ChangeProperty(ref _organizationName, value);
        }
    }

    public string OrganizationDescription
    {
        get => _organizationDescription;
        set
        {
            ChangeProperty(ref _organizationDescription, value);
        }
    }

    public bool DialogResult
    {
        get => _dialogResult;
        private set
        {
            _dialogResult = value;
            DialogComplete?.Invoke(this, EventArgs.Empty);
        }
    }

    public OrganizationModel Data => new()
    {
        Id = _updateOrganizationId,

        Name = OrganizationName,
        Description = OrganizationDescription
    };

    public RelayCommand AcceptCommand { get; }
    public RelayCommand DenyCommand { get; }

    public OrganizationDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(OrganizationModel data)
    {
        _updateOrganizationId = data.Id;

        OrganizationName = data.Name;
        OrganizationDescription = data.Description ?? string.Empty;
    }

    private void Accept()
    {
        if (OrganizationName == null || OrganizationName == string.Empty)
        {
            _messageService.ShowErrorMessage("Введите название");
            return;
        }

        DialogResult = true;
    }

    private void Deny()
    {
        OrganizationName = string.Empty;
        OrganizationDescription = string.Empty;

        DialogResult = false;
    }
}