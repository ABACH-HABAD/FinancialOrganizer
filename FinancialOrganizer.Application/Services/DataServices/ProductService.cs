using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FinancialOrganizer.Application.Services.DataServices;

public class ProductService(IProductRepository repository, IValidator<ProductModel> validator) : IProductService
{
    private readonly IProductRepository _repository = repository;
    private readonly IValidator<ProductModel> _validator = validator;

    public async Task<DataResult<ProductModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            ProductModel? product = await _repository.GetByIdAsync(id, cancellationToken);

            return DataResult<ProductModel>.Success(product);
        }
        catch (Exception ex)
        {
            return DataResult<ProductModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<ProductModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<ProductModel> products = await _repository.GetAllProductsAsync(cancellationToken);

            return DataResult<List<ProductModel>>.Success(products);
        }
        catch (Exception ex)
        {
            return DataResult<List<ProductModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(ProductModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _repository.AddProductAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(ProductModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _repository.UpdateProductAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(ProductModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);

            await _repository.DeleteProductAsync(data.Id, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
}