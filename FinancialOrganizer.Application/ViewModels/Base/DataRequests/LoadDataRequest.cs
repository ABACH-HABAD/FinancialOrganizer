using System.Collections.ObjectModel;

namespace FinancialOrganizer.Application.ViewModels.Base.DataRequests;

internal record LoadDataRequest<T>(ObservableCollection<T> DataCollection);