using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.RepositoryTests;

public class ProductTypeTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IProductTypeRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IProductTypeRepository productTypeRepository = scope.ServiceProvider.GetRequiredService<IProductTypeRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        await SeedDataAsync(scope);

        try
        {
            await test(productTypeRepository);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    private static async Task SeedDataAsync(IServiceScope scope)
    {
        IProductCategoryRepository repository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        await repository.AddProductCategoryAsync(new ProductCategoryModel { Id = 1, Name = "Молочные продукты" });
        await repository.AddProductCategoryAsync(new ProductCategoryModel { Id = 1, Name = "Газированные напитки" });
    }

    private static async Task<ProductTypeModel?> GetByNameAsync(IProductTypeRepository productTypeRepository, string productTypeName)
    {
        return (await productTypeRepository.GetAllAsync()).FirstOrDefault(type => type.Name == productTypeName);
    }

    [Fact]
    public async Task CreateProductType()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            model = await GetByNameAsync(productTypeRepository, productTypeName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateAndUpdateProductType()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";
        string nextProductTypeName = "Кока-кола";

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            model = await GetByNameAsync(productTypeRepository, productTypeName);
            if (model != null)
            {
                await productTypeRepository.UpdateProductTypeAsync(new ProductTypeModel { Id = model.Id, Name = nextProductTypeName, Category = model.Category });
                model = await productTypeRepository.GetByIdAsync(model.Id);
            }
        });

        //Assert
        Assert.True(model != null && model.Name == nextProductTypeName);
    }

    [Fact]
    public async Task CreateAndDeleteProductType()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            model = await GetByNameAsync(productTypeRepository, productTypeName);
            if (model != null)
            {
                await productTypeRepository.DeleteProductTypeAsync(model.Id);
            }
            model = await GetByNameAsync(productTypeRepository, productTypeName);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreateProductTypeWithNullName()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string? productTypeName = null;

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName!, Category = categoryModel });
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
    public async Task CreateProductTypeWithEmptyName()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            model = await GetByNameAsync(productTypeRepository, productTypeName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task GetUnexistingProductType()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        int randomId = _random.Next(100, 10000);

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            model = await productTypeRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task UpdateUnexistingProductType()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.UpdateProductTypeAsync(new ProductTypeModel { Id = randomId });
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
    public async Task DeleteUnexistingProductType()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.DeleteProductTypeAsync(randomId);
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
    public async Task UpdateingProductTypeNameToNull()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            ProductTypeModel? model = await GetByNameAsync(productTypeRepository, productTypeName);

            if (model == null) Assert.Fail("Регион небыл создан");

            try
            {
                await productTypeRepository.UpdateProductTypeAsync(new ProductTypeModel { Id = model.Id, Name = null!, Category = model.Category! });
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
    public async Task CreateProductTypeWithNullCategory()
    {
        //Arrange
        ProductCategoryModel? categoryModel = null;
        string productTypeName = "Молоко";

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });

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
    public async Task CreateProductTypeWithNullCategoryAndNullName()
    {
        //Arrange
        ProductCategoryModel? categoryModel = null;
        string? productTypeName = null;

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName!, Category = categoryModel });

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
    public async Task CreateProductTypeWithNullCategoryAndEmptyName()
    {
        //Arrange
        ProductCategoryModel? categoryModel = null;
        string? productTypeName = string.Empty;

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });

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
    public async Task CreateProductTypeWithUnexistingCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductCategoryModel categoryModel = new() { Id = randomId };
        string productTypeName = "Молоко";

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });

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
    public async Task CreateProductTypeWithUnexistingCategoryAndNullName()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductCategoryModel categoryModel = new() { Id = randomId };
        string? productTypeName = null;

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName!, Category = categoryModel });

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
    public async Task CreateProductTypeWithUnexistingCategoryAndEmptyName()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        ProductCategoryModel categoryModel = new() { Id = randomId };
        string productTypeName = string.Empty;

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });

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
    public async Task CreateProductTypeWithNull()
    {
        //Arrange
        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(null!);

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
    public async Task UpdateProductTypeWithCategory()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        ProductCategoryModel nextCategoryModel = new() { Id = 2 };

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            model = await GetByNameAsync(productTypeRepository, productTypeName);

            if (model == null) Assert.Fail("Не создано");

            ProductTypeModel nextModel = new() { Id = model.Id, Category = nextCategoryModel, Name = model.Name };
            await productTypeRepository.UpdateProductTypeAsync(nextModel);

            model = await GetByNameAsync(productTypeRepository, productTypeName);
        });

        //Assert
        Assert.True(model != null && model.Name == productTypeName && model.Category!.Id == nextCategoryModel.Id);
    }

    [Fact]
    public async Task UpdateProductTypeWithCategoryAndName()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        ProductCategoryModel nextCategoryModel = new() { Id = 2 };
        string nextProductTypeName = "Кока-кола";

        ProductTypeModel? model = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
            model = await GetByNameAsync(productTypeRepository, productTypeName);

            if (model == null) Assert.Fail("Не создано");

            ProductTypeModel nextModel = new() { Id = model.Id, Category = nextCategoryModel, Name = nextProductTypeName };
            await productTypeRepository.UpdateProductTypeAsync(nextModel);

            model = await GetByNameAsync(productTypeRepository, nextProductTypeName);
        });

        //Assert
        Assert.True(model != null && model.Name == nextProductTypeName && model.Category!.Id == nextCategoryModel.Id);
    }

    [Fact]
    public async Task UpdateProductTypeWithUnexistingCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        ProductCategoryModel nextCategoryModel = new() { Id = randomId };

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
                ProductTypeModel? model = await GetByNameAsync(productTypeRepository, productTypeName);

                if (model == null) Assert.Fail("Не создано");

                ProductTypeModel nextModel = new() { Id = model.Id, Category = nextCategoryModel, Name = model.Name };
                await productTypeRepository.UpdateProductTypeAsync(nextModel);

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
    public async Task UpdateProductTypeWithUnexistingCategoryAndNullName()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        ProductCategoryModel nextCategoryModel = new() { Id = randomId };
        string? nextProductTypeName = null;

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
                ProductTypeModel? model = await GetByNameAsync(productTypeRepository, productTypeName);

                if (model == null) Assert.Fail("Не создано");

                ProductTypeModel nextModel = new() { Id = model.Id, Category = nextCategoryModel, Name = nextProductTypeName! };
                await productTypeRepository.UpdateProductTypeAsync(nextModel);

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
    public async Task UpdateProductTypeWithNull()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
                ProductTypeModel? model = await GetByNameAsync(productTypeRepository, productTypeName);

                if (model == null) Assert.Fail("Не создано");

                await productTypeRepository.UpdateProductTypeAsync(null!);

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
    public async Task CreateTwoProductTypeWithOneName()
    {
        //Arrange
        ProductCategoryModel categoryModel = new() { Id = 1 };
        string productTypeName = "Молоко";

        bool? hasError = null;

        //Act
        await RunTest(async productTypeRepository =>
        {
            try
            {
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
                await productTypeRepository.AddProductTypeAsync(new ProductTypeModel { Name = productTypeName, Category = categoryModel });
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