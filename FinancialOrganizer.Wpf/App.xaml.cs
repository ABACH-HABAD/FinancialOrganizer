using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Wpf.Classes;
using FinancialOrganizer.Wpf.Windows;

namespace FinancialOrganizer.Wpf;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : System.Windows.Application
{
    private readonly IHost _host;
    public static IServiceProvider Services { get; private set; } = null!;

    public App()
    {
        SQLitePCL.Batteries.Init();

        _host = Host.CreateDefaultBuilder()
        .ConfigureServices(services =>
        {
            services.AddDataBaseClasses();
            services.AddBuisnessLogic();
            services.AddViewsServices();
            services.AddViewModels();
            services.AddWindows();
        })
        .Build();

        Services = _host.Services;
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await _host.StartAsync();

        await ApplyMigrationAsync();

        MainWindow mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    private static async Task ApplyMigrationAsync()
    {
        try
        {
            using IServiceScope scope = Services.CreateScope();

            ApplicationContext context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

            await context.Database.EnsureCreatedAsync();
            await context.Database.MigrateAsync();
            await context.SeedDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show
            (
                messageBoxText: $"Ошибка при миграции базы данных: {ex.Message}",
                caption: "Ошибка",
                button: MessageBoxButton.OK,
                icon: MessageBoxImage.Error
            );
            throw;
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await _host.StopAsync();

        _host.Dispose();

        base.OnExit(e);
    }
}