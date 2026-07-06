using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;

namespace FinancialOrganizer.Test.RepositoryTests;

public class OrganizationTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IOrganizationRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IOrganizationRepository organizationRepository = scope.ServiceProvider.GetRequiredService<IOrganizationRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        try
        {
            await test(organizationRepository);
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
        string organizationName = "Пятёрочка";
        string organizationDescription = "Продуктовый магазин";

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            model = await organizationRepository.GetByNameAsync(organizationName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateAndUpdateOrganization()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string organizationDescription = "Продуктовый магазин";

        string nextOrganizationName = "DNS";
        string nextOrganizationDescription = "Магазин электроники";

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            model = await organizationRepository.GetByNameAsync(organizationName);

            if (model != null)
            {
                await organizationRepository.UpdateOrganizationAsync(new OrganizationModel { Id = model.Id, Name = nextOrganizationName, Description = nextOrganizationDescription });
                model = await organizationRepository.GetByIdAsync(model.Id);
            }
        });

        //Assert
        Assert.True(model != null && model.Name == nextOrganizationName);
    }

    [Fact]
    public async Task CreateAndDeleteOrganization()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string organizationDescription = "Продуктовый магазин";

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            model = await organizationRepository.GetByNameAsync(organizationName);
            if (model != null)
            {
                await organizationRepository.DeleteOrganizationAsync(model.Id);
            }
            model = await organizationRepository.GetByNameAsync(organizationName);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreateOrganizationWithNullName()
    {
        //Arrange
        string? organizationName = null;
        string organizationDescription = "Продуктовый магазин";

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName!, Description = organizationDescription });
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
    public async Task CreateOrganizationWithNullDescription()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string? organizationDescription = null;

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription! });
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
    public async Task CreateOrganizationWithNullNameAndDescription()
    {
        //Arrange
        string? organizationName = null;
        string? organizationDescription = null;

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName!, Description = organizationDescription! });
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
    public async Task CreateOrganizationWithNull()
    {
        //Arrange
        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.AddOrganizationAsync(null!);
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
    public async Task CreateOrganizationWithEmptyName()
    {
        //Arrange
        string organizationName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится
        string organizationDescription = "Продуктовый магазин";

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            model = await organizationRepository.GetByNameAsync(organizationName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateOrganizationWithDescription()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string organizationDescription = string.Empty;

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            model = await organizationRepository.GetByNameAsync(organizationName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateOrganizationWithEmptyNameAndDescription()
    {
        //Arrange
        string organizationName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится
        string organizationDescription = string.Empty;

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            model = await organizationRepository.GetByNameAsync(organizationName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task GetUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        OrganizationModel? model = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            model = await organizationRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task UpdateUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);
        string organizationName = "Магнит";

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.UpdateOrganizationAsync(new OrganizationModel { Id = randomId, Name = organizationName });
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
    public async Task DeleteUnexistingOrganization()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.DeleteOrganizationAsync(randomId);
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
    public async Task UpdateingOrganizationNameToNull()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string organizationDescription = "Продуктовы магазин";

        string? nextName = null!;

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            OrganizationModel? organizationModel = await organizationRepository.GetByNameAsync(organizationName);

            if (organizationModel == null) Assert.Fail("Организация небыла создана");

            try
            {
                await organizationRepository.UpdateOrganizationAsync(new OrganizationModel { Id = organizationModel.Id, Name = nextName! });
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
    public async Task UpdateingOrganizationDescriptionToNull()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string organizationDescription = "Продуктовы магазин";

        string? nextDescription = null;

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            OrganizationModel? organizationModel = await organizationRepository.GetByNameAsync(organizationName);

            if (organizationModel == null) Assert.Fail("Организация небыла создана");

            try
            {
                await organizationRepository.UpdateOrganizationAsync(new OrganizationModel { Id = organizationModel.Id, Description = nextDescription! });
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
    public async Task UpdateingOrganizationNameAndDescriptionToNull()
    {
        //Arrange
        string organizationName = "Пятёрочка";
        string organizationDescription = "Продуктовы магазин";

        string? nextName = null!;
        string? nextDescription = null;

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName, Description = organizationDescription });
            OrganizationModel? organizationModel = await organizationRepository.GetByNameAsync(organizationName);

            if (organizationModel == null) Assert.Fail("Регион небыл создан");

            try
            {
                await organizationRepository.UpdateOrganizationAsync(new OrganizationModel { Id = organizationModel.Id, Name = nextName!, Description = nextDescription });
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
    public async Task CreateTwoOrganizationsWithOneName()
    {
        //Arrange
        string organizationName = "Пятёрочка";

        bool? hasError = null;

        //Act
        await RunTest(async organizationRepository =>
        {
            try
            {
                await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName });
                await organizationRepository.AddOrganizationAsync(new OrganizationModel { Name = organizationName });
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