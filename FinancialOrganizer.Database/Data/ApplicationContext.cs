using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Database.Data.Configurations;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data;

public class ApplicationContext(DataBaseConnectionString dataBaseConnectionString) : DbContext
{
    private readonly DataBaseConnectionString _databaseConnectionString = dataBaseConnectionString;

    internal DbSet<RegionEntity> Regions => Set<RegionEntity>();
    internal DbSet<OrganizationEntity> Organizations => Set<OrganizationEntity>();
    internal DbSet<StoreEntity> Stores => Set<StoreEntity>();
    internal DbSet<ProductEntity> Products => Set<ProductEntity>();
    internal DbSet<ProductCategoryEntity> ProductCategories => Set<ProductCategoryEntity>();
    internal DbSet<ProductTypeEntity> ProductTypes => Set<ProductTypeEntity>();
    internal DbSet<ConsumptionEntity> Consumptions => Set<ConsumptionEntity>();
    internal DbSet<ConsumptionTypeEntity> ConsumptionTypes => Set<ConsumptionTypeEntity>();
    internal DbSet<IncomeEntity> Incomes => Set<IncomeEntity>();
    internal DbSet<IncomeSourceEntity> IncomeSources => Set<IncomeSourceEntity>();
    internal DbSet<PaymentTypeEntity> PaymentTypes => Set<PaymentTypeEntity>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(_databaseConnectionString.ConnectionString, options =>
        {
            options.CommandTimeout(60);
            options.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery);
        });

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ConsumptionConfiguration());
        modelBuilder.ApplyConfiguration(new ConsumptionTypeConfiguration());
        modelBuilder.ApplyConfiguration(new IncomeConfiguration());
        modelBuilder.ApplyConfiguration(new IncomeSourceConfiguration());
        modelBuilder.ApplyConfiguration(new OrganizationConfiguration());
        modelBuilder.ApplyConfiguration(new PaymentTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ProductCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ProductTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ProductConfiguration());
        modelBuilder.ApplyConfiguration(new RegionConfiguration());
        modelBuilder.ApplyConfiguration(new StoreConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionTypeConfiguration());

        base.OnModelCreating(modelBuilder);
    }

    public async Task CreateDataBaseAsync()
    {
        await Database.EnsureCreatedAsync();
    }

    /// <summary>
    /// НЕ используйте это без причины! Данный метод создавался в первую очередь для принудительной отчисткии тестовой БД.
    /// </summary>
    /// <returns></returns>
    internal async Task ForceCleanAsync()
    {
        await Incomes.ExecuteDeleteAsync();
        await Consumptions.ExecuteDeleteAsync();
        await IncomeSources.ExecuteDeleteAsync();
        await ConsumptionTypes.ExecuteDeleteAsync();
        await Products.ExecuteDeleteAsync();
        await ProductTypes.ExecuteDeleteAsync();
        await ProductCategories.ExecuteDeleteAsync();
        await PaymentTypes.ExecuteDeleteAsync();
        await Stores.ExecuteDeleteAsync();
        await Regions.ExecuteDeleteAsync();
        await Organizations.ExecuteDeleteAsync();
    }
}