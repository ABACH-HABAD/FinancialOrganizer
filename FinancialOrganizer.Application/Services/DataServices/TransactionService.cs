using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;

namespace FinancialOrganizer.Application.Services.DataServices;

public class TransactionService(IIncomeService incomeService, IConsumptionService consumptionService) : ITransactionService
{
    private readonly IIncomeService _incomeService = incomeService;
    private readonly IConsumptionService _consumptionService = consumptionService;

    public async Task<DataResult<BaseTransactionModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Просто не исользуй это. Ок?");
    }

    public async Task<DataResult<List<BaseTransactionModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<BaseTransactionModel> transactions = [];

        try
        {
            DataResult<List<IncomeModel>> incomesResult = await _incomeService.GetAllAsync(cancellationToken);
            if (!incomesResult.IsSuccess) return DataResult<List<BaseTransactionModel>>.Failure(incomesResult.Message!);

            DataResult<List<ConsumptionModel>> consumptionsResult = await _consumptionService.GetAllAsync(cancellationToken);
            if (!consumptionsResult.IsSuccess) return DataResult<List<BaseTransactionModel>>.Failure(consumptionsResult.Message!);

            transactions.AddRange(incomesResult.Data!);
            transactions.AddRange(consumptionsResult.Data!);

            transactions = [.. transactions.OrderByDescending(transaction => transaction.Time)];

            return DataResult<List<BaseTransactionModel>>.Success(transactions);
        }
        catch (Exception ex)
        {
            return DataResult<List<BaseTransactionModel>>.Failure(ex.Message, transactions);
        }
    }

    public async Task<ServiceResult> AddAsync(BaseTransactionModel data, CancellationToken cancellationToken = default)
    {
        if (data is IncomeModel incomeModel)
        {
            return await _incomeService.AddAsync(incomeModel, cancellationToken);
        }
        else if (data is ConsumptionModel consumptionModel)
        {
            return await _consumptionService.AddAsync(consumptionModel, cancellationToken);
        }
        else throw new InvalidOperationException("Требуется чётко указать каким типом транзакции является операция: доход (IncomeModel) или расход (ConsumptionModel)");
    }

    public async Task<ServiceResult> UpdateAsync(BaseTransactionModel data, CancellationToken cancellationToken = default)
    {
        if (data is IncomeModel incomeModel)
        {
            return await _incomeService.UpdateAsync(incomeModel, cancellationToken);
        }
        else if (data is ConsumptionModel consumptionModel)
        {
            return await _consumptionService.UpdateAsync(consumptionModel, cancellationToken);
        }
        else throw new InvalidOperationException("Требуется чётко указать каким типом транзакции является операция: доход (IncomeModel) или расход (ConsumptionModel)");
    }

    public async Task<ServiceResult> DeleteAsync(BaseTransactionModel data, CancellationToken cancellationToken = default)
    {
        if (data is IncomeModel incomeModel)
        {
            return await _incomeService.DeleteAsync(incomeModel, cancellationToken);
        }
        else if (data is ConsumptionModel consumptionModel)
        {
            return await _consumptionService.DeleteAsync(consumptionModel, cancellationToken);
        }
        else throw new InvalidOperationException("Требуется чётко указать каким типом транзакции является операция: доход (IncomeModel) или расход (ConsumptionModel)");
    }
}