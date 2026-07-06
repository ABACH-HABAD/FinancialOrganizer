using System.Windows.Input;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.ViewModels.Base.DataRequests;

internal record UpdateDataRequest<T>(string DialogTitle, T Data, ICommand DataReloadCommand, object[]? RequredData = null)
: BaseRequest(DialogTitle)
where T : BaseModel;
