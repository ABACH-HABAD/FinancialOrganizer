using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Database.Repository;

public class IncomeRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IIncomeRepository
{
    public async Task<IncomeModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        IncomeModel? income = await _applicationContext.Incomes
        .ToIncomeModel()
        .FirstOrDefaultAsync(income => income.Id == id, cancellationToken);

        return income;
    }

    public async Task<List<IncomeModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<IncomeModel> incomeModels = await _applicationContext.Incomes
        .ToIncomeModel()
        .ToListAsync(cancellationToken);

        return incomeModels;
    }

    public async Task AddIncomeAsync(IncomeModel income, CancellationToken cancellationToken = default)
    {
        IncomeEntity incomeEntity = new()
        {
            IncomeSourceId = income.IncomeSource.Id,
            PaymentTypeId = income.PaymentType.Id,
            Price = income.Price,
            Time = income.Time
        };

        await _applicationContext.Incomes.AddAsync(incomeEntity, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateIncomeAsync(IncomeModel income, CancellationToken cancellationToken = default)
    {
        IncomeEntity incomeEntity = new()
        {
            IncomeSourceId = income.IncomeSource.Id,
            PaymentTypeId = income.PaymentType.Id,
            Price = income.Price,
            Time = income.Time
        };

        await _applicationContext.Incomes.AddAsync(incomeEntity, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteIncomeAsync(int id, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Incomes
        .Where(income => income.Id == id)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}