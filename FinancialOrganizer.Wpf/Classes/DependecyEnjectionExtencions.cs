using Microsoft.Extensions.DependencyInjection;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Repository;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Application.Services.DataServices;
using FinancialOrganizer.Application.ViewModels;
using FinancialOrganizer.Application.ViewModels.DialogViewModels;
using FinancialOrganizer.Wpf.Classes.Services;
using FinancialOrganizer.Wpf.Windows;
using FinancialOrganizer.Wpf.Windows.DialogWindows;

namespace FinancialOrganizer.Wpf.Classes;

public static class DependecyEnjectionExtencions
{
    public static IServiceCollection AddDataBaseClasses(this IServiceCollection services)
    {
        services.AddSingleton(new DataBaseConnectionString("Data Source=database.db"));
        services.AddDbContext<ApplicationContext>();

        services.AddScoped<IIncomeRepository, IncomeRepository>();
        services.AddScoped<IConsumptionRepository, ConsumptionRepository>();
        services.AddScoped<IConsumptionTypeRepository, ConsumptionTypeRepository>();
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
        services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IIncomeSourcesRepository, IncomeSourcesRepository>();
        services.AddScoped<IPaymentTypeRepository, PaymentTypeRepository>();

        return services;
    }

    public static IServiceCollection AddBuisnessLogic(this IServiceCollection services)
    {
        services.AddScoped<IValidator<BaseTransactionModel>, TransactionValidator>();
        services.AddScoped<IValidator<IncomeModel>, IncomeValidator>();
        services.AddScoped<IValidator<ConsumptionModel>, ConsumptionValidator>();
        services.AddScoped<IValidator<ConsumptionTypeModel>, ConsumptionTypeValidator>();
        services.AddScoped<IValidator<ProductCategoryModel>, ProductCategoryValidator>();
        services.AddScoped<IValidator<ProductTypeModel>, ProductTypeValidator>();
        services.AddScoped<IValidator<ProductModel>, ProductValidator>();
        services.AddScoped<IValidator<RegionModel>, RegionValidator>();
        services.AddScoped<IValidator<OrganizationModel>, OrganizationValidator>();
        services.AddScoped<IValidator<StoreModel>, StoreValidator>();
        services.AddScoped<IValidator<IncomeSourceModel>, IncomeSourceValidator>();
        services.AddScoped<IValidator<PaymentTypeModel>, PaymentTypeValidator>();

        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<IConsumptionService, ConsumptionService>();
        services.AddScoped<IConsumptionTypeService, ConsumptionTypeService>();
        services.AddScoped<IProductCategoryService, ProductCategoryService>();
        services.AddScoped<IProductTypeService, ProductTypeService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IRegionService, RegionService>();
        services.AddScoped<IOrganizationService, OrganizationService>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IIncomeSorcesService, IncomeSorcesService>();
        services.AddScoped<IPaymentTypeService, PaymentTypeService>();

        return services;
    }

    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        services.AddSingleton<MainViewModel>();

        services.AddTransient<TransactionDialogViewModel>();
        services.AddTransient<ProductDialogViewModel>();
        services.AddTransient<ConsumptionTypeDialogViewModel>();
        services.AddTransient<RegionDialogViewModel>();
        services.AddTransient<OrganizationDialogViewModel>();
        services.AddTransient<StoreDialogViewModel>();
        services.AddTransient<ProductCategoryDialogViewModel>();
        services.AddTransient<ProductTypeDialogViewModel>();
        services.AddTransient<IncomeSourceDialogViewModel>();
        services.AddTransient<PaymentTypeDialogViewModel>();

        return services;
    }

    public static IServiceCollection AddWindows(this IServiceCollection services)
    {
        services.AddSingleton<MainWindow>();

        services.AddTransient<TransactionDialogWindow>();
        services.AddTransient<ProductDialogWindow>();
        services.AddTransient<ConsumptionTypeDialogWindow>();
        services.AddTransient<RegionDialogWindow>();
        services.AddTransient<OrganizationDialogWindow>();
        services.AddTransient<StoreDialogWindow>();
        services.AddTransient<ProductCategoryDialogWindow>();
        services.AddTransient<ProductTypeDialogWindow>();
        services.AddTransient<IncomeSourceDialogWindow>();
        services.AddTransient<PaymentTypeDialogWindow>();

        return services;
    }

    public static IServiceCollection AddViewsServices(this IServiceCollection services)
    {
        services.AddSingleton<IScopeService, AppScopeSerivce>();

        services.AddSingleton<IViewModelViewMap, WindowViewModeViewMapService>();
        services.AddSingleton<IMessageService, WindowMessageService>();
        services.AddSingleton<IResultMessageService, WindowResultMessageService>();
        services.AddSingleton<IDialogService, WindowDialogService>();

        return services;
    }
}