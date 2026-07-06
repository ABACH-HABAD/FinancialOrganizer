using System.Windows;

namespace FinancialOrganizer.Wpf.Windows.DialogWindows;

/// <summary>
/// Логика взаимодействия для CreateRegionWindow.xaml
/// </summary>
public partial class RegionDialogWindow : Window
{
    public string RegionName { get; private set; } = string.Empty;

    public RegionDialogWindow()
    {
        InitializeComponent();
    }
}