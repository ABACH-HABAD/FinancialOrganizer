using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class ProductCategoryService(IValidator<ProductCategoryModel> validator, IProductCategoryRepository productCategoryRepository) : IProductCategoryService
{
    private readonly IValidator<ProductCategoryModel> _validator = validator;
    private readonly IProductCategoryRepository _productCategoryRepository = productCategoryRepository;

    public async Task<DataResult<ProductCategoryModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            ProductCategoryModel? productCategory = await _productCategoryRepository.GetByIdAsync(id, cancellationToken);

            if (productCategory != null) return DataResult<ProductCategoryModel>.Success(productCategory);
            else return DataResult<ProductCategoryModel>.Failure("категория продукта не найдена", productCategory);
        }
        catch (Exception ex)
        {
            return DataResult<ProductCategoryModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<ProductCategoryModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<ProductCategoryModel> categories = await _productCategoryRepository.GetAllAsync(cancellationToken);

            return DataResult<List<ProductCategoryModel>>.Success(categories);
        }
        catch (Exception ex)
        {
            return DataResult<List<ProductCategoryModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(ProductCategoryModel productCategoryModel, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(productCategoryModel);
            if (!validationResult.IsSuccess) return validationResult;

            await _productCategoryRepository.AddProductCategoryAsync(productCategoryModel, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось создать категорию товаров");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(string productCategoryName, CancellationToken cancellationToken = default)
    {
        return await AddAsync(new ProductCategoryModel { Name = productCategoryName }, cancellationToken);
    }

    public async Task<ServiceResult> UpdateAsync(ProductCategoryModel productCategoryModel, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(productCategoryModel);
            if (!validationResult.IsSuccess) return validationResult;

            await _productCategoryRepository.UpdateProductCategoryAsync(productCategoryModel, cancellationToken);
            return ServiceResult.Success();

        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Failure("Неудалось обновить данные");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _productCategoryRepository.DeleteProductCategoryAsync(id, cancellationToken);
            return ServiceResult.Success();

        }
        catch (DeleteOperationException)
        {
            return ServiceResult.Failure("Невозможно удалить! В категории ещё есть товары");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(ProductCategoryModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}