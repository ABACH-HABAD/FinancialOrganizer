using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.RepositoryTests;

public class ConsumptionTypeTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IConsumptionTypeRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IConsumptionTypeRepository consumptionTypeRepository = scope.ServiceProvider.GetRequiredService<IConsumptionTypeRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        try
        {
            await test(consumptionTypeRepository);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    [Fact]
    public async Task CreateConsumptionType()
    {
        //Arrange
        string consumptionTypeName = "Покупка";

        ConsumptionTypeModel? model = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            await consumptionTypeRepository.AddConsumptionTypeAsync(consumptionTypeName);
            model = await consumptionTypeRepository.GetByNameAsync(consumptionTypeName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateAndUpdateConsumptionType()
    {
        //Arrange
        string consumptionTypeName = "Покупка";
        string nextConsumptionTypeName = "Услуга";

        ConsumptionTypeModel? model = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            await consumptionTypeRepository.AddConsumptionTypeAsync(consumptionTypeName);
            model = await consumptionTypeRepository.GetByNameAsync(consumptionTypeName);
            if (model != null)
            {
                await consumptionTypeRepository.UpdateConsumptionTypeAsync(new ConsumptionTypeModel { Id = model.Id, Name = nextConsumptionTypeName });
                model = await consumptionTypeRepository.GetByIdAsync(model.Id);
            }
        });

        //Assert
        Assert.True(model != null && model.Name == nextConsumptionTypeName);
    }

    [Fact]
    public async Task CreateAndDeleteConsumptionType()
    {
        //Arrange
        string consumptionTypeName = "Покупка";

        ConsumptionTypeModel? model = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            await consumptionTypeRepository.AddConsumptionTypeAsync(consumptionTypeName);
            model = await consumptionTypeRepository.GetByNameAsync(consumptionTypeName);
            if (model != null)
            {
                await consumptionTypeRepository.DeleteConsumptionTypeAsync(model.Id);
            }
            model = await consumptionTypeRepository.GetByNameAsync(consumptionTypeName);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreateConsumptionTypeWithNullName()
    {
        //Arrange
        string? consumptionTypeName = null;

        bool? hasError = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            try
            {
                await consumptionTypeRepository.AddConsumptionTypeAsync(consumptionTypeName!);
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
    public async Task CreateConsumptionTypeWithEmptyName()
    {
        //Arrange
        string consumptionTypeName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится

        ConsumptionTypeModel? model = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            await consumptionTypeRepository.AddConsumptionTypeAsync(consumptionTypeName);
            model = await consumptionTypeRepository.GetByNameAsync(consumptionTypeName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task GetUnexistingConsumptionType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        ConsumptionTypeModel? model = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            model = await consumptionTypeRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task UpdateUnexistingConsumptionType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            try
            {
                await consumptionTypeRepository.UpdateConsumptionTypeAsync(new ConsumptionTypeModel { Id = randomId });
                hasError = false;
            }
            catch
            {
                hasError = true;
            }
        });

        //Assert
        Assert.False(hasError);
    }

    [Fact]
    public async Task DeleteUnexistingConsumptionType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            try
            {
                await consumptionTypeRepository.DeleteConsumptionTypeAsync(randomId);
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
    public async Task UpdateingConsumptionTypeNameToNull()
    {
        //Arrange
        string consumptionTypeName = "Покупка";

        bool? hasError = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            await consumptionTypeRepository.AddConsumptionTypeAsync(consumptionTypeName);
            ConsumptionTypeModel? consumptionTypeModel = await consumptionTypeRepository.GetByNameAsync(consumptionTypeName);

            if (consumptionTypeModel == null) Assert.Fail("Регион небыл создан");

            try
            {
                await consumptionTypeRepository.UpdateConsumptionTypeAsync(new ConsumptionTypeModel { Id = consumptionTypeModel.Id, Name = null! });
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
    public async Task CreateTwoConsumptionTypesWithOneName()
    {
        //Arrange
        string consumptionType = "Сбер";

        bool? hasError = null;

        //Act
        await RunTest(async consumptionTypeRepository =>
        {
            try
            {
                await consumptionTypeRepository.AddConsumptionTypeAsync(new ConsumptionTypeModel { Name = consumptionType });
                await consumptionTypeRepository.AddConsumptionTypeAsync(new ConsumptionTypeModel { Name = consumptionType });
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