using System.Windows.Input;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.ViewModels.Base.DataRequests;

internal record DeleteDataRequest<T>(string Title, string Message, T Data, ICommand DataReloadCommand)
: BaseRequest(Title)
where T : BaseModel;