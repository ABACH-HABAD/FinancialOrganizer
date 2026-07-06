using System.Windows;

namespace FinancialOrganizer.Wpf.Windows.DialogWindows;

/// <summary>
/// Логика взаимодействия для CreatePayTypeWindow.xaml
/// </summary>
public partial class PaymentTypeDialogWindow : Window
{
    public string PayTypeName { get; private set; } = string.Empty;
    public PaymentTypeDialogWindow()
    {
        InitializeComponent();
    }
}