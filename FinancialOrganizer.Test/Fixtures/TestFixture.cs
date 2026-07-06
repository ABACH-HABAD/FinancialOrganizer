using Microsoft.Extensions.DependencyInjection;
using FinancialOrganizer.Database.Data;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Test.Fixtures;

public class TestFixture : IAsyncLifetime
{
    public IServiceProvider ServiceProvider { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        IServiceCollection services = new ServiceCollection();

        services.AddSingleton(new DataBaseConnectionString("DataSource=:memory:"));
        services.AddDbContext<ApplicationContext>();

        services.AddDataBaseRepositories();
        services.AddBuisnessLogic();
        services.AddViewModels();
        services.AddViewsServices();

        ServiceProvider = services.BuildServiceProvider();
    }

    public async Task DisposeAsync()
    {
        using IServiceScope scope = ServiceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

        await applicationContext.Database.EnsureDeletedAsync();
        await applicationContext.DisposeAsync();
    }
}