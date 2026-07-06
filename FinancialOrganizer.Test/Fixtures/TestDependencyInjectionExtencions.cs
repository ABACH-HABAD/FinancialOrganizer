using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Application.Services.DataServices;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Application.ViewModels;
using FinancialOrganizer.Application.ViewModels.DialogViewModels;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Repository;
using FinancialOrganizer.Test.Fixtures.SubstituteServices;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialOrganizer.Test.Fixtures;

public static class TestDependencyInjectionExtencions
{
    public static IServiceCollection AddDataBaseRepositories(this IServiceCollection services)
    {
        services.AddScoped<IConsumptionTypeRepository, ConsumptionTypeRepository>();
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
        services.AddScoped<IProductTypeRepository, ProductTypeRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRegionRepository, RegionRepository>();
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IPaymentTypeRepository, PaymentTypeRepository>();

        return services;
    }

    public static IServiceCollection AddBuisnessLogic(this IServiceCollection services)
    {
        services.AddScoped<IValidator<ConsumptionTypeModel>, ConsumptionTypeValidator>();
        services.AddScoped<IValidator<ProductCategoryModel>, ProductCategoryValidator>();
        services.AddScoped<IValidator<ProductTypeModel>, ProductTypeValidator>();
        //services.AddScoped<IValidator<ProductModel>, >();
        services.AddScoped<IValidator<RegionModel>, RegionValidator>();
        services.AddScoped<IValidator<OrganizationModel>, OrganizationValidator>();
        services.AddScoped<IValidator<StoreModel>, StoreValidator>();
        services.AddScoped<IValidator<PaymentTypeModel>, PaymentTypeValidator>();

        services.AddScoped<IConsumptionTypeService, ConsumptionTypeService>();
        services.AddScoped<IProductCategoryService, ProductCategoryService>();
        services.AddScoped<IProductTypeService, ProductTypeService>();
        //services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IRegionService, RegionService>();
        services.AddScoped<IOrganizationService, OrganizationService>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IPaymentTypeService, PaymentTypeService>();

        return services;
    }

    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        services.AddSingleton<MainViewModel>();

        services.AddTransient<ConsumptionTypeDialogViewModel>();
        services.AddTransient<RegionDialogViewModel>();
        services.AddTransient<OrganizationDialogViewModel>();
        services.AddTransient<StoreDialogViewModel>();
        services.AddTransient<ProductCategoryDialogViewModel>();
        services.AddTransient<ProductTypeDialogViewModel>();
        services.AddTransient<PaymentTypeDialogViewModel>();

        return services;
    }

    public static IServiceCollection AddViewsServices(this IServiceCollection services)
    {
        services.AddSingleton<IScopeService, ScopeService>();

        services.AddSingleton<IViewModelViewMap, ViewModelViewMap>();
        services.AddSingleton<IMessageService, MessageService>();
        services.AddSingleton<IResultMessageService, ResultMessageService>();
        services.AddSingleton<IDialogService, DialogService>();

        return services;
    }
}