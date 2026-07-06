using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class ProductTypeService(IValidator<ProductTypeModel> validator, IProductTypeRepository productTypeRepository) : IProductTypeService
{
    private readonly IValidator<ProductTypeModel> _validator = validator;
    private readonly IProductTypeRepository _productTypeRepository = productTypeRepository;

    public async Task<DataResult<ProductTypeModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            ProductTypeModel? productType = await _productTypeRepository.GetByIdAsync(id, cancellationToken);

            if (productType != null) return DataResult<ProductTypeModel>.Success(productType);
            else return DataResult<ProductTypeModel>.Failure("Тип продукта не найден", productType);
        }
        catch (Exception ex)
        {
            return DataResult<ProductTypeModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<ProductTypeModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<ProductTypeModel> productTypes = await _productTypeRepository.GetAllAsync(cancellationToken);

            return DataResult<List<ProductTypeModel>>.Success(productTypes);
        }
        catch (Exception ex)
        {
            return DataResult<List<ProductTypeModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(ProductTypeModel productType, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(productType);
            if (!validationResult.IsSuccess) return validationResult;

            await _productTypeRepository.AddProductTypeAsync(productType, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось создать тип продукта");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
    public async Task<ServiceResult> AddProductTypeAsync(string productTypeName, ProductCategoryModel productCategoryModel, CancellationToken cancellationToken = default)
    {
        return await AddAsync(new ProductTypeModel { Name = productTypeName, Category = productCategoryModel }, cancellationToken);
    }

    public async Task<ServiceResult> UpdateAsync(ProductTypeModel productType, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(productType);
            if (!validationResult.IsSuccess) return validationResult;

            await _productTypeRepository.UpdateProductTypeAsync(productType, cancellationToken);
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
            await _productTypeRepository.DeleteProductTypeAsync(id, cancellationToken);

            return ServiceResult.Success();
        }
        catch (DeleteOperationException)
        {
            return ServiceResult.Failure("Невозможно удалить!");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(ProductTypeModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}