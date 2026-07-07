using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Test.Fixtures;

namespace FinancialOrganizer.Test.ServicesTests;

public class RegionTests(TestFixture fixture, ITestOutputHelper output) : BaseDataServiceTests<RegionModel>, IClassFixture<TestFixture>
{
    private const string NullErrorMessage = "Регион отсутствует\n";
    private const string EmptyNameErrorMessage = "Название региона не может быть пустым\n";
    private const string NullNameErrorMessage = "У региона должно быть название\n";
    private const string CantCreateErrorMessage = "Не удалось создать регион";
    private const string CantDeleteErrorMessage = "Данные получить не удалось";
    private const string CantDeleteUndeleteableErrorMessaage = "Нельзя удалить регион: Межрегиональный";
    private const string CantUpdateErrorMessage = "Неудалось обновить данные";

    private readonly string _firstName = "Москва";
    private readonly string _secondName = "Самара";

    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    protected override bool Compare(RegionModel? model1, RegionModel? model2)
    {
        return
        model1 == model2 ||
        (
            model1 != null &&
            model2 != null &&
            model1.Name == model2.Name &&
            model1.Id == model2.Id
        );
    }

    protected override async Task RunTestAsync(Func<IDataService<RegionModel>, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IRegionService service = scope.ServiceProvider.GetRequiredService<IRegionService>();
        await applicationContext.Database.EnsureCreatedAsync();

        await applicationContext.SeedDataAsync();

        try
        {
            await test(service);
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
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await CreateTestAsync(service, model);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: model,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task CreateSameRegion()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            await CreateTestAsync(service, model);
            result = await CreateTestAsync(service, model);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: model,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task CreateRegionWithEmptyName()
    {
        RegionModel model = new()
        {
            Id = 2,
            Name = string.Empty,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await CreateTestAsync(service, model);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: model,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);

    }

    [Fact]
    public async Task CreateRegionWithNullName()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 2,
            Name = null!,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await CreateTestAsync(service, model);
        });

        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: model,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task CreateNullRegion()
    {
        //Arrange
        RegionModel model = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await CreateTestAsync(service, model);
        });

        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: model,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task UpdateRegion()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName,
        };
        RegionModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullUpdateTestAsync(service, model, nextModel);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: nextModel,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task UpdateRegionWithEmptyName()
    {
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName,
        };
        RegionModel nextModel = new()
        {
            Id = model.Id,
            Name = string.Empty
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullUpdateTestAsync(service, model, nextModel);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: nextModel,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);

    }

    [Fact]
    public async Task UpdateRegionWithNullName()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName,
        };
        RegionModel nextModel = new()
        {
            Id = model.Id,
            Name = null!
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullUpdateTestAsync(service, model, nextModel);
        });

        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: nextModel,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task UpdateNullRegion()
    {
        //Arrange
        RegionModel model = null!;
        RegionModel nextModel = new()
        {
            Id = 2,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullUpdateTestAsync(service, model, nextModel);
        });

        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: nextModel,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task UpdateRegionWithNull()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName
        };
        RegionModel nextModel = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullUpdateTestAsync(service, model, nextModel);
        });

        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: nextModel,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task UpdateRandomRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        RegionModel nextModel = new()
        {
            Id = randomId,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await UpdateTestAsync(service, nextModel);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: nextModel,
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task DeleteRegion()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 2,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullDeleteTestAsync(service, model);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: null!, //мы тестируем удаление, соответственно результат будет null
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task DeleteRandomRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        RegionModel model = new()
        {
            Id = randomId,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullDeleteTestAsync(service, model);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: null!, //мы тестируем удаление, соответственно результат будет null
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }

    [Fact]
    public async Task DeleteUndeleteableRegion()
    {
        //Arrange
        RegionModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantDeleteUndeleteableErrorMessaage;

        DataResult<RegionModel> result = null!;

        //Act
        await RunTestAsync(async service =>
        {
            result = await FullDeleteTestAsync(service, model);
        });


        //Assert
        ServiceResult testResult = Result(
            isErrorExpected: isErrorExpected,
            expectedErrorMessage: exceptedErrorMessage,
            model: null!, //мы тестируем удаление, соответственно результат будет null
            result: result
        );
        if (testResult.IsSuccess) Assert.True(testResult.IsSuccess);
        else Assert.Fail(testResult.Message);
    }
}