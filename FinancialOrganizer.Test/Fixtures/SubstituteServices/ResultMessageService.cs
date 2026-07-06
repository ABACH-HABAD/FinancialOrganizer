using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Test.Fixtures.SubstituteServices;

public class ResultMessageService : IResultMessageService
{
    public void ShowResultMessage(ServiceResult result)
    {
        Console.WriteLine(result.Message);
    }
}