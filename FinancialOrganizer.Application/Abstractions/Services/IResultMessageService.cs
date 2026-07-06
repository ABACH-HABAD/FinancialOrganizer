using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Application.Abstractions.Services;

public interface IResultMessageService
{
    public void ShowResultMessage(ServiceResult result);
}