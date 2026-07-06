using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.RepositoryTests;

public class RegionTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IRegionRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IRegionRepository regionRepository = scope.ServiceProvider.GetRequiredService<IRegionRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        try
        {
            await test(regionRepository);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    [Fact]
    public async Task CreateRegion()
    {
        //Arrange
        string regionName = "Москва";

        RegionModel? model = null;

        //Act
        await RunTest(async regionRepository =>
        {
            await regionRepository.AddRegionAsync(regionName);
            model = await regionRepository.GetByNameAsync(regionName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateAndUpdateRegion()
    {
        //Arrange
        string regionName = "Москва";
        string nextRegionName = "Самара";

        RegionModel? model = null;

        //Act
        await RunTest(async regionRepository =>
        {
            await regionRepository.AddRegionAsync(regionName);
            model = await regionRepository.GetByNameAsync(regionName);
            if (model != null)
            {
                await regionRepository.UpdateRegionAsync(new RegionModel { Id = model.Id, Name = nextRegionName });
                model = await regionRepository.GetByIdAsync(model.Id);
            }
        });

        //Assert
        Assert.True(model != null && model.Name == nextRegionName);
    }

    [Fact]
    public async Task CreateAndDeleteRegion()
    {
        //Arrange
        string regionName = "Москва";

        RegionModel? model = null;

        //Act
        await RunTest(async regionRepository =>
        {
            await regionRepository.AddRegionAsync(regionName);
            model = await regionRepository.GetByNameAsync(regionName);
            if (model != null)
            {
                await regionRepository.DeleteRegionAsync(model.Id);
            }
            model = await regionRepository.GetByNameAsync(regionName);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreateRegionWithNullName()
    {
        //Arrange
        string? regionName = null;

        bool? hasError = null;

        //Act
        await RunTest(async regionRepository =>
        {
            try
            {
                await regionRepository.AddRegionAsync(regionName!);
                hasError = false;
            }
            catch
            {
                hasError = true;
            }
        });

        //Assert
        Assert.True(hasError);
    }

    [Fact]
    public async Task CreateRegionWithEmptyName()
    {
        //Arrange
        string regionName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится

        RegionModel? model = null;

        //Act
        await RunTest(async regionRepository =>
        {
            await regionRepository.AddRegionAsync(regionName);
            model = await regionRepository.GetByNameAsync(regionName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task GetUnexistingRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? model = null;

        //Act
        await RunTest(async regionRepository =>
        {
            model = await regionRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task UpdateUnexistingRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async regionRepository =>
        {
            try
            {
                await regionRepository.UpdateRegionAsync(new RegionModel { Id = randomId });
                hasError = false;
            }
            catch
            {
                hasError = true;
            }
        });

        //Assert
        Assert.True(hasError);
    }

    [Fact]
    public async Task DeleteUnexistingRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async regionRepository =>
        {
            try
            {
                await regionRepository.DeleteRegionAsync(randomId);
                hasError = false;
            }
            catch
            {
                hasError = true;
            }
        });

        //Assert
        Assert.False(hasError); //Ошибки сдесь нету
    }

    [Fact]
    public async Task UpdateingRegionNameToNull()
    {
        //Arrange
        string regionName = "Москва";

        bool? hasError = null;

        //Act
        await RunTest(async regionRepository =>
        {
            await regionRepository.AddRegionAsync(regionName);
            RegionModel? regionModel = await regionRepository.GetByNameAsync(regionName);

            if (regionModel == null) Assert.Fail("Регион небыл создан");

            try
            {
                await regionRepository.UpdateRegionAsync(new RegionModel { Id = regionModel.Id, Name = null! });
                hasError = false;
            }
            catch
            {
                hasError = true;
            }
        });

        //Assert
        Assert.True(hasError);
    }

    [Fact]
    public async Task CreateTwoRegionWithOneName()
    {
        //Arrange
        string regionName = "Москва";

        bool? hasError = null;

        //Act
        await RunTest(async regionRepository =>
        {
            try
            {
                await regionRepository.AddRegionAsync(regionName);
                await regionRepository.AddRegionAsync(regionName);
                hasError = false;
            }
            catch
            {
                hasError = true;
            }
        });

        //Assert
        Assert.True(hasError);
    }
}