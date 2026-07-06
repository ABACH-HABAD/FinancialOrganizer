using System.Windows.Input;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.Base;
using FinancialOrganizer.Application.ViewModels.Base.Commands;

namespace FinancialOrganizer.Application.ViewModels.DialogViewModels;

public class RegionDialogViewModel : BaseViewModel, IDialogViewModel, IDataViewModel<RegionModel>, IUpdateViewModel<RegionModel>
{
    private readonly IMessageService _messageService;

    private int _updateRegionId;
    private bool _dialogResult;

    private string _regionName = string.Empty;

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

    public string RegionName
    {
        get => _regionName;
        set
        {
            ChangeProperty(ref _regionName, value);
        }
    }

    public event EventHandler? DialogComplete;

    public RegionModel Data => new() { Id = _updateRegionId, Name = RegionName };

    public RegionDialogViewModel(IMessageService messageService)
    {
        _messageService = messageService;

        AcceptCommand = new RelayCommand(Accept);
        DenyCommand = new RelayCommand(Deny);
    }

    public void SetData(RegionModel data)
    {
        _updateRegionId = data.Id;
        RegionName = data.Name;
    }

    private void Accept()
    {
        if (RegionName == null || RegionName == string.Empty)
        {
            _messageService.ShowErrorMessage("Укажите название");
            return;
        }

        DialogResult = true;
    }

    private void Deny()
    {
        DialogResult = false;
    }
}