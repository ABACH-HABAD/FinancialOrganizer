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

public class ProductTypeTests(TestFixture fixture, ITestOutputHelper output) : BaseDataServiceTests<ProductTypeModel>, IClassFixture<TestFixture>
{
    private const string NullErrorMessage = "Тип продукта отсутствует\n";
    private const string EmptyNameErrorMessage = "Название типа продукта не может быть пустым\n";
    private const string NullNameErrorMessage = "У типа продукта должно быть название\n";
    private const string CantDeleteErrorMessage = "Данные получить не удалось";
    private const string CantUpdateErrorMessage = "Неудалось обновить данные";
    private const string CantCreateErrorMessage = "Не удалось создать тип продукта";
    private const string NullCategoryErrorMessage = "У типа продукта должно быть категория\n";
    private const string NullCategoryNameErrorMessage = "У категории продукта должно быть название\n";
    private const string EmptyCategoryNameErrorMessage = "Название категории продукта не может быть пустым\n";

    private readonly string _firstName = "Молоко";
    private readonly string _secondName = "Кока-кола";

    private readonly string _firstCategoryName = "Молочная продукция";
    private readonly string _secondCategoryName = "Газированные напитки";

    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    protected override string DeleteErrorMessage => "Тип продукта не найден";

    protected override bool Compare(ProductTypeModel? model1, ProductTypeModel? model2)
    {
        return
        model1 == model2 ||
        (
            model1 != null &&
            model2 != null &&
            model1.Name == model2.Name &&
            model1.Id == model2.Id &&
            model1.Category != null &&
            model2.Category != null &&
            model1.Category.Id == model2.Category.Id
        );
    }

    protected override async Task RunTestAsync(Func<IDataService<ProductTypeModel>, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IProductTypeService service = scope.ServiceProvider.GetRequiredService<IProductTypeService>();
        await applicationContext.Database.EnsureCreatedAsync();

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
        IProductCategoryRepository repository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        await repository.AddProductCategoryAsync(new ProductCategoryModel { Id = 1, Name = _firstCategoryName });
        await repository.AddProductCategoryAsync(new ProductCategoryModel { Id = 1, Name = _secondCategoryName });
    }

    [Fact]
    public async Task CreateProductType()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateSameProductType()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateProductTypeWithEmptyName()
    {
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = string.Empty,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateProductTypeWithNullName()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = null!,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateNullProductType()
    {
        //Arrange
        ProductTypeModel model = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateProductTypeWithNullCategory()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = null!
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullCategoryErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateProductTypeWithRandomCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = randomId, Name = _firstCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantCreateErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateProductTypeWithCategoryWithEmptyName()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = string.Empty },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyCategoryNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task CreateProductTypeWithCategoryWithNullName()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = null! },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullCategoryNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductType()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName,
            Category = new() { Id = 2, Name = _secondCategoryName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithEmptyName()
    {
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = string.Empty,
            Category = new() { Id = 2, Name = _secondCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithNullName()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = null!,
            Category = new() { Id = 2, Name = _secondCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateNullProductType()
    {
        //Arrange
        ProductTypeModel model = null!;
        ProductTypeModel nextModel = new()
        {
            Id = 1,
            Name = _secondName,
            Category = new() { Id = 2, Name = _secondCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithNull()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = null!;
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateRandomProductType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductTypeModel nextModel = new()
        {
            Id = randomId,
            Name = _secondName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = CantUpdateErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithNullCategory()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = null!,
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName,
            Category = new() { Id = 2, Name = _secondCategoryName },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullCategoryErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithRandomCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName,
            Category = new() { Id = randomId },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyCategoryNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithCategoryWithEmptyName()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName,
            Category = new() { Id = 2, Name = string.Empty },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = EmptyCategoryNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task UpdateProductTypeWithCategoryWithNullName()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        ProductTypeModel nextModel = new()
        {
            Id = model.Id,
            Name = _secondName,
            Category = new() { Id = 2, Name = null! },
        };
        bool isErrorExpected = true;
        string exceptedErrorMessage = NullCategoryNameErrorMessage;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task DeleteProductType()
    {
        //Arrange
        ProductTypeModel model = new()
        {
            Id = 1,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductTypeModel> result = null!;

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
    public async Task DeleteRandomProductType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductTypeModel model = new()
        {
            Id = randomId,
            Name = _firstName,
            Category = new() { Id = 1, Name = _firstCategoryName },
        };
        bool isErrorExpected = false;
        string exceptedErrorMessage = ServiceResult.OK;

        DataResult<ProductTypeModel> result = null!;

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