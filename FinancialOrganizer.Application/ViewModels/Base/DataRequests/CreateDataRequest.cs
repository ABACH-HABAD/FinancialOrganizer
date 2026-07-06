using System.Windows.Input;

namespace FinancialOrganizer.Application.ViewModels.Base.DataRequests;

internal record CreateDataRequest(string DialogTitle, ICommand DataReloadCommand, object[]? RequredData = null)
: BaseRequest(DialogTitle);