using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.ServicesTests;

public class StoreTests(TestFixture fixture, ITestOutputHelper output) : BaseDataServiceTests<StoreModel>, IClassFixture<TestFixture>
{
    private const string NullErrorMessage = "Магазин отсутствует\n";
    private const string NullOrganizationErrorMessage = "У магазина должно быть организация\n";
    private const string NullRegionErrorMessage = "У магазина должно быть регион\n";
    private const string OrganizationEmptyNameErrorMessage = "Название организации не может быть пустым\n";
    private const string OrganizationNullNameErrorMessage = "У организации должно быть название\n";
    private const string RegionEmptyNameErrorMessage = "Название региона не может быть пустым\n";
    private const string RegionNullNameErrorMessage = "У региона должно быть название\n";
    private const string CantCreateErrorMessage = "Не удалось добавить магазин";
    private const string CantDeleteErrorMessage = "Данные получить не удалось";
    private const string CantUpdateErrorMessage = "Неудалось обновить данные";

    private readonly string _firstAddress = "ул. Ленина, 67";
    private readonly string _secondAddress = "ул. Пушкина, 52";

    private readonly string _firstRegionName = "Москва";
    private readonly string _secondRegionName = "Самара";

    private readonly string _firstOrganizationName = "Пятёрочка";
    private readonly string _secondOrganizationName = "Магнит";

    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    protected override string DeleteErrorMessage => "Магазин не найден";

    protected override bool Compare(StoreModel? model1, StoreModel? model2)
    {
        return
        model1 == model2 ||
        (
            model1 != null &&
            model2 != null &&
            model1.Address == model2.Address &&
            model1.Id == model2.Id &&
            model1.Organization != null &&
            model2.Organization != null &&
            model1.Organization.Id == model2.Organization.Id &&
            (
                model1.Region == model2.Region ||
                (
                    model1.Region != null &&
                    model2.Region != null &&
                    model1.Region.Id == model2.Region.Id
                )
            )
        );
    }

    protected override async Task RunTestAsync(Func<IDataService<StoreModel>, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IStoreService service = scope.ServiceProvider.GetRequiredService<IStoreService>();
        await applicationContext.Database.EnsureCreatedAsync();

        await applicationContext.SeedDataAsync();
        await SeedDataAsync(scope);

        try
        {
            await test(service);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    private async Task SeedDataAsync(IServiceScope scope)
    {
        IRegionRepository regionRepository = scope.ServiceProvider.GetRequiredService<IRegionRepository>();
        await regionRepository.AddRegionAsync(_firstRegionName);
        await regionRepository.AddRegionAsync(_secondRegionName);

        IOrganizationRepository organizationRepository = scope.ServiceProvider.GetRequiredService<IOrganizationRepository>();
        await organizationRepository.AddOrganizationAsync(new OrganizationModel { Id = 1, Name = _firstOrganizationName });
        await organizationRepository.AddOrganizationAsync(new OrganizationModel { Id = 2, Name = _secondOrganizationName });
    }

    [Fact]
    public async Task CreateStore()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateSameStore()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithEmptyAddress()
    {
        StoreModel model = new()
        {
            Id = 1,
            Address = string.Empty,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithNullAddress()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = null!,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithNullRegion()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = null!,
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullRegionErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithRandomRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = randomId, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithRegionWithNullName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = null! },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = RegionNullNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithRegionWithEmptyName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = string.Empty },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = RegionEmptyNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithNullOrganization()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = null!,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullOrganizationErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithRandomOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = randomId, Name = _firstOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithOrganizationWithNullName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = null! },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = OrganizationNullNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateStoreWithOrganizationWithEmptyName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = string.Empty },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = OrganizationEmptyNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task CreateNullStore()
    {
        //Arrange
        StoreModel model = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStore()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithEmptyName()
    {
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = string.Empty,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithNullName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = null!,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateNullStore()
    {
        //Arrange
        StoreModel model = null!;
        StoreModel nextModel = new()
        {
            Id = 1,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithNull()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateRandomStore()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        StoreModel nextModel = new()
        {
            Id = randomId,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithNullRegion()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = null!,
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullRegionErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithRandomRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = randomId, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithRegionWithNullName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = null! },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = RegionNullNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithRegionWithEmptyName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = string.Empty },
            Organization = new() { Id = 2, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = RegionEmptyNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithNullOrganization()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = null!,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullOrganizationErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithRandomOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = randomId, Name = _secondOrganizationName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithOrganizationWithNullName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = null! },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = OrganizationNullNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task UpdateStoreWithOrganizationWithEmptyName()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        StoreModel nextModel = new()
        {
            Id = model.Id,
            Address = _secondAddress,
            Region = new() { Id = 3, Name = _secondRegionName },
            Organization = new() { Id = 2, Name = string.Empty },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = OrganizationEmptyNameErrorMessage;

        DataResult<StoreModel> result = null!;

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
    public async Task DeleteStore()
    {
        //Arrange
        StoreModel model = new()
        {
            Id = 1,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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
    public async Task DeleteRandomStore()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        StoreModel model = new()
        {
            Id = randomId,
            Address = _firstAddress,
            Region = new() { Id = 2, Name = _firstRegionName },
            Organization = new() { Id = 1, Name = _firstOrganizationName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<StoreModel> result = null!;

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