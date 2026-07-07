using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Test.Fixtures;

namespace FinancialOrganizer.Test.ServicesTests;

public class ConsumptionTypeTests(TestFixture fixture, ITestOutputHelper output) : BaseDataServiceTests<ConsumptionTypeModel>, IClassFixture<TestFixture>
{
    private const string NullErrorMessage = "Тип расходов отсутствует\n";
    private const string EmptyNameErrorMessage = "Тип расходов  не может быть пустым\n";
    private const string NullNameErrorMessage = "У тип расходов должно быть название\n";
    private const string CantCreateErrorMessage = "Не удалось создать тип расходов";
    private const string CantDeleteErrorMessage = "Данные получить не удалось";
    private const string CantUpdateErrorMessage = "Неудалось обновить данные";

    private readonly string _firstName = "Покупка";
    private readonly string _secondName = "Услуга";

    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    protected override string DeleteErrorMessage => "Не удалось найти тип оплаты";

    protected override bool Compare(ConsumptionTypeModel? model1, ConsumptionTypeModel? model2)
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

    protected override async Task RunTestAsync(Func<IDataService<ConsumptionTypeModel>, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IConsumptionTypeService service = scope.ServiceProvider.GetRequiredService<IConsumptionTypeService>();
        await applicationContext.Database.EnsureCreatedAsync();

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
    public async Task CreateConsumptionType()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task CreateSameConsumptionType()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task CreateConsumptionTypeWithEmptyName()
    {
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = string.Empty,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task CreateConsumptionTypeWithNullName()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = null!,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task CreateNullConsumptionType()
    {
        //Arrange
        ConsumptionTypeModel model = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task UpdateConsumptionType()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        ConsumptionTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task UpdateConsumptionTypeWithEmptyName()
    {
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        ConsumptionTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = string.Empty
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task UpdateConsumptionTypeWithNullName()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        ConsumptionTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = null!
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task UpdateNullConsumptionType()
    {
        //Arrange
        ConsumptionTypeModel model = null!;
        ConsumptionTypeModel nextModel = new()
        {
            Id = 1,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task UpdateConsumptionTypeWithNull()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName
        };
        ConsumptionTypeModel nextModel = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task UpdateRandomConsumptionType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ConsumptionTypeModel nextModel = new()
        {
            Id = randomId,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task DeleteConsumptionType()
    {
        //Arrange
        ConsumptionTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ConsumptionTypeModel> result = null!;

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
    public async Task DeleteRandomConsumptionType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ConsumptionTypeModel model = new()
        {
            Id = randomId,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ConsumptionTypeModel> result = null!;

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