using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Test.Fixtures.SubstituteServices;

public class MessageService : IMessageService
{
    public void ShowErrorMessage(string message, string header = "Ошибка")
    {
        Console.WriteLine(message);
    }

    public void ShowInformationMessage(string message, string header = "Внимание")
    {
        Console.WriteLine(message);
    }

    public bool ShowQuestionMessage(string message, string header = "?")
    {
        Console.WriteLine(message);
        return true;
    }
}
