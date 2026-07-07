using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Test.Fixtures;

namespace FinancialOrganizer.Test.ServicesTests;

public class ProductCategoryTests(TestFixture fixture, ITestOutputHelper output) : BaseDataServiceTests<ProductCategoryModel>, IClassFixture<TestFixture>
{
    private const string NullErrorMessage = "Категория продукта отсутствует\n";
    private const string EmptyNameErrorMessage = "Название категории продукта не может быть пустым\n";
    private const string NullNameErrorMessage = "У категории продукта должно быть название\n";
    private const string CantCreateErrorMessage = "Не удалось создать категорию товаров";
    private const string CantDeleteErrorMessage = "Данные получить не удалось";
    private const string CantUpdateErrorMessage = "Неудалось обновить данные";

    private readonly string _firstName = "Молочная продукция";
    private readonly string _secondName = "Газированные напитки";

    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    protected override string DeleteErrorMessage => "категория продукта не найдена";

    protected override bool Compare(ProductCategoryModel? model1, ProductCategoryModel? model2)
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

    protected override async Task RunTestAsync(Func<IDataService<ProductCategoryModel>, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IProductCategoryService service = scope.ServiceProvider.GetRequiredService<IProductCategoryService>();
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
    public async Task CreateProductCategory()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task CreateSameProductCategory()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task CreateProductCategoryWithEmptyName()
    {
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = string.Empty,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task CreateProductCategoryWithNullName()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = null!,
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task CreateNullProductCategory()
    {
        //Arrange
        ProductCategoryModel model = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task UpdateProductCategory()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        ProductCategoryModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task UpdateProductCategoryWithEmptyName()
    {
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        ProductCategoryModel nextModel = new()
        {
            Id = model.Id,
            Name = string.Empty
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task UpdateProductCategoryWithNullName()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        ProductCategoryModel nextModel = new()
        {
            Id = model.Id,
            Name = null!
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task UpdateNullProductCategory()
    {
        //Arrange
        ProductCategoryModel model = null!;
        ProductCategoryModel nextModel = new()
        {
            Id = 1,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task UpdateProductCategoryWithNull()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName
        };
        ProductCategoryModel nextModel = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task UpdateRandomProductCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductCategoryModel nextModel = new()
        {
            Id = randomId,
            Name = _secondName
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task DeleteProductCategory()
    {
        //Arrange
        ProductCategoryModel model = new()
        {
            Id = 1,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductCategoryModel> result = null!;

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
    public async Task DeleteRandomProductCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductCategoryModel model = new()
        {
            Id = randomId,
            Name = _firstName,
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductCategoryModel> result = null!;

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