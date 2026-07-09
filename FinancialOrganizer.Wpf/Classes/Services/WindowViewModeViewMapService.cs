using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.ViewModels.DialogViewModels;
using FinancialOrganizer.Wpf.Windows.DialogWindows;

namespace FinancialOrganizer.Wpf.Classes.Services;

public class WindowViewModeViewMapService : IViewModelViewMap
{
    private readonly Dictionary<Type, Type> _viewsMap = new()
    {
        {typeof(TransactionDialogViewModel), typeof(TransactionDialogWindow) },
        {typeof(ProductDialogViewModel), typeof(ProductDialogWindow)  },
        {typeof(ConsumptionTypeDialogViewModel), typeof(ConsumptionTypeDialogWindow) },
        {typeof(OrganizationDialogViewModel), typeof(OrganizationDialogWindow) },
        {typeof(PaymentTypeDialogViewModel), typeof(PaymentTypeDialogWindow) },
        {typeof(ProductCategoryDialogViewModel), typeof(ProductCategoryDialogWindow) },
        {typeof(ProductTypeDialogViewModel), typeof(ProductTypeDialogWindow) },
        {typeof(RegionDialogViewModel), typeof(RegionDialogWindow) },
        {typeof(IncomeSourceDialogViewModel), typeof(IncomeSourceDialogWindow) },
        {typeof(StoreDialogViewModel), typeof(StoreDialogWindow) },
    };

    public Dictionary<Type, Type> ViewsMap => _viewsMap;
}
