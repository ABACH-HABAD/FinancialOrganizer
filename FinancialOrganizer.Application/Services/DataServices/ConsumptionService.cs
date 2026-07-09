using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class ConsumptionService(IProductService productService, IConsumptionRepository consumptionRepository, IValidator<ConsumptionModel> validator) : IConsumptionService
{
    private readonly IProductService _productService = productService;
    private readonly IConsumptionRepository _consumptionRepository = consumptionRepository;
    private readonly IValidator<ConsumptionModel> _validator = validator;

    public async Task<DataResult<ConsumptionModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            ConsumptionModel? consumption = await _consumptionRepository.GetByIdAsync(id, cancellationToken);

            if (consumption != null) return DataResult<ConsumptionModel>.Success(consumption);
            else return DataResult<ConsumptionModel>.Failure("Не удалось получить расход", consumption);
        }
        catch (Exception ex)
        {
            return DataResult<ConsumptionModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<ConsumptionModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<ConsumptionModel> consumptions = await _consumptionRepository.GetAllAsync(cancellationToken);

            return DataResult<List<ConsumptionModel>>.Success(consumptions);
        }
        catch (Exception ex)
        {
            return DataResult<List<ConsumptionModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(ConsumptionModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _consumptionRepository.AddConsumptionAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось создать расход");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
    public async Task<ServiceResult> UpdateAsync(ConsumptionModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _consumptionRepository.UpdateConsumptionAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(ConsumptionModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ServiceResult result = await _productService.DeleteAsync(data.Product, cancellationToken);
            if (!result.IsSuccess) return result;

            await _consumptionRepository.DeleteConsumptionAsync(data.Id, cancellationToken);

            return ServiceResult.Success();
        }
        catch (DeleteOperationException)
        {
            return ServiceResult.Failure("Не удалось удалить расход");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
}