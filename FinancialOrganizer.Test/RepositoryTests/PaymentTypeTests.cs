using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Test.Fixtures;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace FinancialOrganizer.Test.RepositoryTests;

public class PaymentTypeTests(TestFixture fixture, ITestOutputHelper output) : IClassFixture<TestFixture>
{
    private readonly IServiceProvider _serviceProvider = fixture.ServiceProvider;
    private readonly ITestOutputHelper _output = output;

    private readonly Random _random = new();

    private async Task RunTest(Func<IPaymentTypeRepository, Task> test)
    {
        using IServiceScope scope = _serviceProvider.CreateScope();
        ApplicationContext applicationContext = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        await using IDbContextTransaction transaction = await applicationContext.Database.BeginTransactionAsync();
        IPaymentTypeRepository paymentTypeRepository = scope.ServiceProvider.GetRequiredService<IPaymentTypeRepository>();
        await applicationContext.Database.EnsureCreatedAsync();

        try
        {
            await test(paymentTypeRepository);
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    [Fact]
    public async Task CreatePaymentType()
    {
        //Arrange
        string paymentTypeName = "Сбер";

        PaymentTypeModel? model = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
            model = await paymentTypeRepository.GetByNameAsync(paymentTypeName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task CreateAndUpdatePaymentType()
    {
        //Arrange
        string paymentTypeName = "Сбер";
        string nextPaymentTypeName = "ТБанк";

        PaymentTypeModel? model = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
            model = await paymentTypeRepository.GetByNameAsync(paymentTypeName);
            if (model != null)
            {
                await paymentTypeRepository.UpdatePaymentTypeAsync(new PaymentTypeModel { Id = model.Id, Name = nextPaymentTypeName });
                model = await paymentTypeRepository.GetByIdAsync(model.Id);
            }
        });

        //Assert
        Assert.True(model != null && model.Name == nextPaymentTypeName);
    }

    [Fact]
    public async Task CreateAndDeletePaymentType()
    {
        //Arrange
        string paymentTypeName = "Сбер";

        PaymentTypeModel? model = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
            model = await paymentTypeRepository.GetByNameAsync(paymentTypeName);
            if (model != null)
            {
                await paymentTypeRepository.DeletePaymentTypeAsync(model.Id);
            }
            model = await paymentTypeRepository.GetByNameAsync(paymentTypeName);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task CreatePaymentTypeWithNullName()
    {
        //Arrange
        string? paymentTypeName = null;

        bool? hasError = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            try
            {
                await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName! });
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
    public async Task CreatePaymentTypeWithEmptyName()
    {
        //Arrange
        string paymentTypeName = string.Empty; //Репозитории не производят валидацию данных, так что создать получится

        PaymentTypeModel? model = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
            model = await paymentTypeRepository.GetByNameAsync(paymentTypeName);
        });

        //Assert
        Assert.NotNull(model);
    }

    [Fact]
    public async Task GetUnexistingPaymentType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        PaymentTypeModel? model = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            model = await paymentTypeRepository.GetByIdAsync(randomId);
        });

        //Assert
        Assert.Null(model);
    }

    [Fact]
    public async Task UpdateUnexistingPaymentType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            try
            {
                await paymentTypeRepository.UpdatePaymentTypeAsync(new PaymentTypeModel { Id = randomId });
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
    public async Task DeleteUnexistingPaymentType()
    {
        //Arrange
        int randomId = _random.Next(100, 10000);

        bool? hasError = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            try
            {
                await paymentTypeRepository.DeletePaymentTypeAsync(randomId);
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
    public async Task UpdateingPaymentTypeNameToNull()
    {
        //Arrange
        string paymentTypeName = "Сбер";

        bool? hasError = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
            PaymentTypeModel? paymentTypeModel = await paymentTypeRepository.GetByNameAsync(paymentTypeName);

            if (paymentTypeModel == null) Assert.Fail("Регион небыл создан");

            try
            {
                await paymentTypeRepository.UpdatePaymentTypeAsync(new PaymentTypeModel { Id = paymentTypeModel.Id, Name = null! });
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
    public async Task CreateTwoPaymentTypesWithOneName()
    {
        //Arrange
        string paymentTypeName = "Сбер";

        bool? hasError = null;

        //Act
        await RunTest(async paymentTypeRepository =>
        {
            try
            {
                await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
                await paymentTypeRepository.AddPaymentTypeAsync(new PaymentTypeModel { Name = paymentTypeName });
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