using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Application.Services.DataServices;

public class IncomeSorcesService(IIncomeSourcesRepository incomeSourcesRepository, IValidator<IncomeSourceModel> validator) : IIncomeSorcesService
{
    private readonly IIncomeSourcesRepository _incomeSourcesRepository = incomeSourcesRepository;
    private readonly IValidator<IncomeSourceModel> _validator = validator;

    public async Task<DataResult<IncomeSourceModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            IncomeSourceModel? incomeSourceModel = await _incomeSourcesRepository.GetByIdAsync(id, cancellationToken);
            if (incomeSourceModel != null) return DataResult<IncomeSourceModel>.Success(incomeSourceModel);
            else return DataResult<IncomeSourceModel>.Failure("Не удалось получить данные");
        }
        catch (Exception ex)
        {
            return DataResult<IncomeSourceModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<IncomeSourceModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<IncomeSourceModel> incomeSourceModels = await _incomeSourcesRepository.GetAllAsync(cancellationToken);
            return DataResult<List<IncomeSourceModel>>.Success(incomeSourceModels);
        }
        catch (Exception ex)
        {
            return DataResult<List<IncomeSourceModel>>.Failure(ex.Message);
        }
    }


    public async Task<ServiceResult> AddAsync(IncomeSourceModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _incomeSourcesRepository.AddIncomeSourceAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
    public async Task<ServiceResult> UpdateAsync(IncomeSourceModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _incomeSourcesRepository.UpdateIncomeSourceAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Failure("Невозможно изменить источник дохода");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(IncomeSourceModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            await _incomeSourcesRepository.DeleteIncomeSourceAsync(data.Id, cancellationToken);

            return ServiceResult.Success();
        }
        catch (DeleteOperationException)
        {
            return ServiceResult.Failure("Невозможно удалить источник дохода");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
}