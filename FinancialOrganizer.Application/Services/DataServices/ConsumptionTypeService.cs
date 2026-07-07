using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class ConsumptionTypeService(IValidator<ConsumptionTypeModel> validator, IConsumptionTypeRepository consumptionTypeRepository) : IConsumptionTypeService
{
    private readonly IValidator<ConsumptionTypeModel> _validator = validator;
    private readonly IConsumptionTypeRepository _consumptionTypeRepository = consumptionTypeRepository;

    public async Task<DataResult<ConsumptionTypeModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            ConsumptionTypeModel? consumptionType = await _consumptionTypeRepository.GetByIdAsync(id, cancellationToken);

            if (consumptionType != null) return DataResult<ConsumptionTypeModel>.Success(consumptionType);
            else return DataResult<ConsumptionTypeModel>.Failure("Не удалось найти тип оплаты", consumptionType);
        }
        catch (Exception ex)
        {
            return DataResult<ConsumptionTypeModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<ConsumptionTypeModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<ConsumptionTypeModel> consumptionTypes = await _consumptionTypeRepository.GetAllAsync(cancellationToken);

            return DataResult<List<ConsumptionTypeModel>>.Success(consumptionTypes);
        }
        catch (Exception ex)
        {
            return DataResult<List<ConsumptionTypeModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(ConsumptionTypeModel consumptionType, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(consumptionType);
            if (!validationResult.IsSuccess) return validationResult;

            await _consumptionTypeRepository.AddConsumptionTypeAsync(consumptionType, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось создать тип расходов");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(string consumptionTypeName, CancellationToken cancellationToken = default)
    {
        return await AddAsync(new ConsumptionTypeModel { Name = consumptionTypeName }, cancellationToken);
    }

    public async Task<ServiceResult> UpdateAsync(ConsumptionTypeModel consumptionTypeModel, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(consumptionTypeModel);
            if (!validationResult.IsSuccess) return validationResult;

            await _consumptionTypeRepository.UpdateConsumptionTypeAsync(consumptionTypeModel, cancellationToken);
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
            await _consumptionTypeRepository.DeleteConsumptionTypeAsync(id, cancellationToken);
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

    public async Task<ServiceResult> DeleteAsync(ConsumptionTypeModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}