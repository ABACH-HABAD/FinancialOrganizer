using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;

namespace FinancialOrganizer.Application.Services.DataServices;

public class IncomeService(IIncomeRepository incomeRepository, IValidator<IncomeModel> validator) : IIncomeService
{
    private readonly IIncomeRepository _incomeRepository = incomeRepository;
    private readonly IValidator<IncomeModel> _validator = validator;

    public async Task<DataResult<IncomeModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            IncomeModel? income = await _incomeRepository.GetByIdAsync(id, cancellationToken);

            if (income != null) return DataResult<IncomeModel>.Success(income);
            else return DataResult<IncomeModel>.Failure("Не удалось получить доход", income);
        }
        catch (Exception ex)
        {
            return DataResult<IncomeModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<IncomeModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<IncomeModel> incomes = await _incomeRepository.GetAllAsync(cancellationToken);
            return DataResult<List<IncomeModel>>.Success(incomes);
        }
        catch (Exception ex)
        {
            return DataResult<List<IncomeModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(IncomeModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _incomeRepository.AddIncomeAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(IncomeModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(data);
            if (!validationResult.IsSuccess) return validationResult;

            await _incomeRepository.UpdateIncomeAsync(data, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(IncomeModel data, CancellationToken cancellationToken = default)
    {
        try
        {
            await _incomeRepository.DeleteIncomeAsync(data.Id, cancellationToken);

            return ServiceResult.Success();
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
}