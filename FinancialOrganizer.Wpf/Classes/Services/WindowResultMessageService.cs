using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Wpf.Classes.Services;

public class WindowResultMessageService(IMessageService messageService) : IResultMessageService
{
    public void ShowResultMessage(ServiceResult result)
    {
        if (!result.IsSuccess)
        {
            messageService.ShowErrorMessage(result.Message ?? "Ошибка");
        }
    }
}