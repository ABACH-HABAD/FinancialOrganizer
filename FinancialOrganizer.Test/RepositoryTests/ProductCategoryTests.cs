using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Repository;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.RepositoryTests;

public class ProductCategoryTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IProductCategoryRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IProductCategoryRepository productCategoryRepository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        try
        {
            await test(productCategoryRepository);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    private static async Task<ProductCategoryModel?> GetByNameAsync(IProductCategoryRepository productCategoryRepository, string productCategoryName)
    {
        return (await productCategoryRepository.GetAllAsync()).Find(category => category.Name == productCategoryName);
    }

    [Fact]
    public async Task CreateProductCategory()
    {
        //Arrange
        string productCategoryName = "Молочная продукция";

        ProductCategoryModel? model = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            await productCategoryRepository.AddProductCategoryAsync(productCategoryName);
            model = await GetByNameAsync(productCategoryRepository, productCategoryName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateAndUpdateProductCategory()
    {
        //Arrange
        string productCategoryName = "Молочная продукция";
        string nextProductCategoryName = "Газированные напитки";

        ProductCategoryModel? model = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            await productCategoryRepository.AddProductCategoryAsync(productCategoryName);
            model = await GetByNameAsync(productCategoryRepository, productCategoryName);
            if (model != null)
            {
                await productCategoryRepository.UpdateProductCategoryAsync(new ProductCategoryModel { Id = model.Id, Name = nextProductCategoryName });
                model = await productCategoryRepository.GetByIdAsync(model.Id);
            }
        });

        //Assert
        Assert.True(model != null && model.Name == nextProductCategoryName);
    }

    [Fact]
    public async Task CreateAndDeleteProductCategory()
    {
        //Arrange
        string productCategoryName = "Молочная продукция";

        ProductCategoryModel? model = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            await productCategoryRepository.AddProductCategoryAsync(productCategoryName);
            model = await GetByNameAsync(productCategoryRepository, productCategoryName);
            if (model != null)
            {
                await productCategoryRepository.DeleteProductCategoryAsync(model.Id);
            }
            model = await GetByNameAsync(productCategoryRepository, productCategoryName);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreateProductCategoryWithNullName()
    {
        //Arrange
        string? productCategoryName = null;

        bool? hasError = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            try
            {
                await productCategoryRepository.AddProductCategoryAsync(productCategoryName!);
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
    public async Task CreateProductCategoryWithEmptyName()
    {
        //Arrange
        string productCategoryName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится

        ProductCategoryModel? model = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            await productCategoryRepository.AddProductCategoryAsync(productCategoryName);
            model = await GetByNameAsync(productCategoryRepository, productCategoryName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task GetUnexistingProductCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        ProductCategoryModel? model = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            model = await productCategoryRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task UpdateUnexistingProductCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            try
            {
                await productCategoryRepository.UpdateProductCategoryAsync(new ProductCategoryModel { Id = randomId });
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
    public async Task DeleteUnexistingProductCategory()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            try
            {
                await productCategoryRepository.DeleteProductCategoryAsync(randomId);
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
    public async Task UpdateingProductCategoryNameToNull()
    {
        //Arrange
        string productCategoryName = "Молочная продукция";

        bool? hasError = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            await productCategoryRepository.AddProductCategoryAsync(productCategoryName);
            ProductCategoryModel? productCategoryModel = await GetByNameAsync(productCategoryRepository, productCategoryName);

            if (productCategoryModel == null) Assert.Fail("Регион небыл создан");

            try
            {
                await productCategoryRepository.UpdateProductCategoryAsync(new ProductCategoryModel { Id = productCategoryModel.Id, Name = null! });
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
    public async Task CreateTwoProductCategoriesWithOneName()
    {
        //Arrange
        string productCategory = "Молочная продукция";

        bool? hasError = null;

        //Act
        await RunTest(async productCategoryRepository =>
        {
            try
            {
                await productCategoryRepository.AddProductCategoryAsync(productCategory);
                await productCategoryRepository.AddProductCategoryAsync(productCategory);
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