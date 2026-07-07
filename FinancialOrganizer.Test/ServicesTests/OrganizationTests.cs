using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Test.Fixtures;

namespace FinancialOrganizer.Test.ServicesTests;

public class OrganizationTests(TestFixture fixture, ITestOutputHelper output) : BaseDataServiceTests<OrganizationModel>, IClassFixture<TestFixture>
{
    private const string NullErrorMessage = "Организация отсутствует\n";
    private const string EmptyNameErrorMessage = "Название организации не может быть пустым\n";
    private const string NullNameErrorMessage = "У организации должно быть название\n";
    private const string CantCreateErrorMessage = "Не удалось создать организацию";
    private const string CantDeleteErrorMessage = "Данные получить не удалось";
    private const string CantUpdateErrorMessage = "Неудалось обновить данные";

    private readonly string _firstName = "Пятёрочка";
    private readonly string _secondName = "Магнит";

    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    protected override string DeleteErrorMessage => "Организация не найдена";

    protected override bool Compare(OrganizationModel? model1, OrganizationModel? model2)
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

    protected override async Task RunTestAsync(Func<IDataService<OrganizationModel>, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IOrganizationService service = scope.ServiceProvider.GetRequiredService<IOrganizationService>();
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
    public async Task CreateOrganization()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<OrganizationModel> result = null!;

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
    public async Task CreateSameOrganization()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task CreateOrganizationWithEmptyName()
    {
        OrganizationModel model = new()
        {
            Id = 1,
            Name = string.Empty,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task CreateOrganizationWithNullName()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = null!,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task CreateNullOrganization()
    {
        //Arrange
        OrganizationModel model = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task UpdateOrganization()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        OrganizationModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<OrganizationModel> result = null!;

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
    public async Task UpdateOrganizationWithEmptyName()
    {
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        OrganizationModel nextModel = new()
        {
            Id = model.Id,
            Name = string.Empty
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task UpdateOrganizationWithNullName()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        OrganizationModel nextModel = new()
        {
            Id = model.Id,
            Name = null!
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task UpdateNullOrganization()
    {
        //Arrange
        OrganizationModel model = null!;
        OrganizationModel nextModel = new()
        {
            Id = 1,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task UpdateOrganizationWithNull()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName
        };
        OrganizationModel nextModel = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task UpdateRandomOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        OrganizationModel nextModel = new()
        {
            Id = randomId,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<OrganizationModel> result = null!;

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
    public async Task DeleteOrganization()
    {
        //Arrange
        OrganizationModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<OrganizationModel> result = null!;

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
    public async Task DeleteRandomOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        OrganizationModel model = new()
        {
            Id = randomId,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<OrganizationModel> result = null!;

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