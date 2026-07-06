using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.RepositoryTests;

public class StoreTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IStoreRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IStoreRepository storeRepository = scope.ServiceProvider.GetRequiredService<IStoreRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        await applicationContext.SeedDataAsync();
        await SeedDataAsync(scope);

        try
        {
            await test(storeRepository);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    private static async Task SeedDataAsync(IServiceScope scope)
    {
        //IProductCategoryRepository categoryRepository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        IOrganizationRepository organizationRepository = scope.ServiceProvider.GetRequiredService<IOrganizationRepository>();
        IRegionRepository regionRepository = scope.ServiceProvider.GetRequiredService<IRegionRepository>();
        //await categoryRepository.AddProductCategoryAsync(new ProductCategoryModel { Id = 1, Name = "Молочные продукты" });
        //await categoryRepository.AddProductCategoryAsync(new ProductCategoryModel { Id = 2, Name = "Газированные напитки" });
        await regionRepository.AddRegionAsync("Москва"); //Id = 2
        await regionRepository.AddRegionAsync("Самара"); //Id = 3
        await organizationRepository.AddOrganizationAsync(new OrganizationModel { Id = 1, Name = "Пятёрdftyrhdочopка12312", Description = "test1" });
        await organizationRepository.AddOrganizationAsync(new OrganizationModel { Id = 2, Name = "Магbnmнdfhasddhdт123123", Description = "test2" });
    }

    /*
    private static async Task Delete(IServiceScope scope)
    {
        IProductCategoryRepository categoryRepository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        IOrganizationRepository organizationRepository = scope.ServiceProvider.GetRequiredService<IOrganizationRepository>();
        IRegionRepository regionRepository = scope.ServiceProvider.GetRequiredService<IRegionRepository>();
        IStoreRepository storeRepository = scope.ServiceProvider.GetRequiredService<IStoreRepository>();
        foreach (StoreModel model in await storeRepository.GetAllAsync())
        {
            await storeRepository.DeleteStoreAsync(model.Id);
        }
    }
    */

    [Fact]
    public async Task CreateStore()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateStoreWithEmptyAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 1 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = string.Empty;

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.NotNull(model);
    }
    /*
    [Fact]
    public async Task CreateStoreWithNullAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 1 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string? storeAddress = null;

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateStoreWithoutAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 1 };
        OrganizationModel organizationModel = new() { Id = 1 };

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.NotNull(model);
    }
    
    [Fact]
    public async Task CreateStoreWithNullRegion()
    {
        //Arrange
        RegionModel? regionModel = null;
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = randomId };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullOrganization()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel? organizationModel = null;
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? regionModel = new() { Id = 1 };
        OrganizationModel organizationModel = new() { Id = randomId };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullRegionAndNullOrganization()
    {
        //Arrange
        RegionModel? regionModel = null;
        OrganizationModel? organizationModel = null;
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingRegionAndNullOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = randomId };
        OrganizationModel? organizationModel = null;
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullRegionAndUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? regionModel = null;
        OrganizationModel organizationModel = new() { Id = randomId };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingRegionAndUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = randomId };
        OrganizationModel organizationModel = new() { Id = randomId };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullRegionAndNullAddress()
    {
        //Arrange
        RegionModel? regionModel = null;
        OrganizationModel organizationModel = new() { Id = 1 };
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingRegionAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = randomId };
        OrganizationModel organizationModel = new() { Id = 1 };
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullOrganizationAndNullAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel? organizationModel = null;
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? regionModel = new() { Id = 1 };
        OrganizationModel organizationModel = new() { Id = randomId };
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullRegionAndNullOrganizationAndNullAddress()
    {
        //Arrange
        RegionModel? regionModel = null;
        OrganizationModel? organizationModel = null;
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingRegionAndNullOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = randomId };
        OrganizationModel? organizationModel = null;
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithNullRegionAndUnexistingOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? regionModel = null;
        OrganizationModel organizationModel = new() { Id = randomId };
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateStoreWithUnexistingRegionAndUnexistingOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = randomId };
        OrganizationModel organizationModel = new() { Id = randomId };
        string? storeAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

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
    public async Task CreateAndDeleteStore()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string? storeAddress = null;

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail();

            await storeRepository.DeleteStoreAsync(model.Id);
            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task DeleteRandomStore()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.DeleteStoreAsync(randomId);

                hasError = true;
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
    public async Task GetRandomStore()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            model = await storeRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreateAndUpdateStore()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = model.Address, Organization = model.Organization, Region = model.Region };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task UpdateStoreAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = model.Organization, Region = model.Region };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Address == nextAddress);
    }

    [Fact]
    public async Task UpdateStoreOrganization()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        OrganizationModel nextOrganizationModel = new() { Id = 2 };

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = model.Address, Organization = nextOrganizationModel, Region = model.Region };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Organization!.Id == nextOrganizationModel!.Id);
    }


    [Fact]
    public async Task UpdateStoreRegion()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel nextRegionModel = new() { Id = 3 };

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = model.Address, Organization = model.Organization, Region = nextRegionModel };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Region!.Id == nextRegionModel!.Id);
    }

    [Fact]
    public async Task UpdateStoreOrganizationAndAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        OrganizationModel nextOrganizationModel = new() { Id = 2 };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = model.Region };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Organization!.Id == nextOrganizationModel!.Id && model.Address == nextAddress);
    }


    [Fact]
    public async Task UpdateStoreRegionAndAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel nextRegionModel = new() { Id = 3 };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = model.Organization, Region = nextRegionModel };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Region!.Id == nextRegionModel!.Id && model.Address == nextAddress);
    }

    [Fact]
    public async Task UpdateStoreRegionAndOrganization()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        OrganizationModel nextOrganizationModel = new() { Id = 2 };
        RegionModel nextRegionModel = new() { Id = 3 };

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = model.Address, Organization = nextOrganizationModel, Region = nextRegionModel };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Region!.Id == nextRegionModel.Id && model.Organization!.Id == nextOrganizationModel.Id);
    }

    [Fact]
    public async Task UpdateStoreRegionAndOrganizationAndAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        OrganizationModel nextOrganizationModel = new() { Id = 2 };
        RegionModel nextRegionModel = new() { Id = 3 };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Region!.Id == nextRegionModel.Id && model.Organization!.Id == nextOrganizationModel.Id && model.Address == nextAddress);
    }

    [Fact]
    public async Task UpdateStoreWithEmptyAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        OrganizationModel nextOrganizationModel = new() { Id = 2 };
        RegionModel nextRegionModel = new() { Id = 3 };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Region!.Id == nextRegionModel.Id && model.Organization!.Id == nextOrganizationModel.Id && model.Address == nextAddress);
    }

    [Fact]
    public async Task UpdateStoreWithNullAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        OrganizationModel nextOrganizationModel = new() { Id = 2 };
        RegionModel nextRegionModel = new() { Id = 3 };
        string? nextAddress = null;

        StoreModel? model = null;

        //Act
        await RunTest(async storeRepository =>
        {
            await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
            model = await storeRepository.GetByIdAsync(1);

            if (model == null) Assert.Fail("Не удалось создать");

            StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
            await storeRepository.UpdateStoreAsync(nextModel);

            model = await storeRepository.GetByIdAsync(1);
        });

        //Assert
        Assert.True(model != null && model.Region!.Id == nextRegionModel.Id && model.Organization!.Id == nextOrganizationModel.Id && model.Address == nextAddress);
    }

    [Fact]
    public async Task UpdateStoreWithNullRegion()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = null;
        OrganizationModel? nextOrganizationModel = new() { Id = 2 };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingRegion()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = 2 };
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullOrganization()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = null;
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullRegionAndNullOrganization()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = null;
        OrganizationModel? nextOrganizationModel = null;
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingRegionAndNullOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = randomId };
        OrganizationModel? nextOrganizationModel = null;
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullRegionAndUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = null;
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingRegionAndUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = randomId };
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string nextAddress = "Приморский бульвар, 52";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullRegionAndNullAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = null;
        OrganizationModel? nextOrganizationModel = new() { Id = 2 };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingRegionAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullOrganizationAndNullAddress()
    {
        //Arrange
        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = null;
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullRegionAndNullOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = null;
        OrganizationModel? nextOrganizationModel = null;
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingRegionAndNullOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = randomId };
        OrganizationModel? nextOrganizationModel = null;
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNullRegionAndUnexistingOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = null;
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithUnexistingRegionAndUnexistingOrganizationAndNullAddress()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        RegionModel? nextRegionModel = new() { Id = randomId };
        OrganizationModel? nextOrganizationModel = new() { Id = randomId };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateStoreWithNull()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel regionModel = new() { Id = 2 };
        OrganizationModel organizationModel = new() { Id = 1 };
        string storeAddress = "Улица Ленина, 67";

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                await storeRepository.AddStoreAsync(new StoreModel { Address = storeAddress, Organization = organizationModel, Region = regionModel });
                model = await storeRepository.GetByIdAsync(1);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel? nextModel = null;
                await storeRepository.UpdateStoreAsync(nextModel!);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateUnexistingStore()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = new() { Id = 2 };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                StoreModel nextModel = new() { Id = randomId, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
    public async Task UpdateNullStore()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        RegionModel? nextRegionModel = new() { Id = 3 };
        OrganizationModel? nextOrganizationModel = new() { Id = 2 };
        string? nextAddress = null;

        StoreModel? model = null;

        bool? hasError = null;

        //Act
        await RunTest(async storeRepository =>
        {
            try
            {
                model = await storeRepository.GetByIdAsync(randomId);

                if (model == null) Assert.Fail("Не удалось создать");

                StoreModel nextModel = new() { Id = model.Id, Address = nextAddress, Organization = nextOrganizationModel, Region = nextRegionModel };
                await storeRepository.UpdateStoreAsync(nextModel);

                model = await storeRepository.GetByIdAsync(1);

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
*/
}