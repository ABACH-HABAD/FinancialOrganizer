using FinancialOrganizer.Application.Abstractions.Services;
using System.Windows;

namespace FinancialOrganizer.Wpf.Classes.Services;

public class WindowMessageService : IMessageService
{
    public void ShowErrorMessage(string message, string header = "Ошибка")
    {
        MessageBox.Show
        (
            caption: header,
            messageBoxText: message,
            button: MessageBoxButton.OK,
            icon: MessageBoxImage.Error
        );
    }

    public void ShowInformationMessage(string message, string header = "Внимание")
    {
        MessageBox.Show
        (
            caption: header,
            messageBoxText: message,
            button: MessageBoxButton.OK,
            icon: MessageBoxImage.Information
        );
    }

    public bool ShowQuestionMessage(string message, string header = "?")
    {
        MessageBoxResult result = MessageBox.Show
        (
            caption: header,
            messageBoxText: message,
            button: MessageBoxButton.YesNo,
            icon: MessageBoxImage.Question
        );

        return (result == MessageBoxResult.Yes);
    }
}