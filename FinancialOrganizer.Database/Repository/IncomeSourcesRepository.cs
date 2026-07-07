using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Database.Repository;

public class IncomeSourcesRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IIncomeSourcesRepository
{
    public async Task<IncomeSourceModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        IncomeSourceModel? incomeSource = await _applicationContext.IncomeSources
        .ToIncomeSourceModel()
        .FirstOrDefaultAsync(source => source.Id == id, cancellationToken);

        return incomeSource;
    }

    public async Task<List<IncomeSourceModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<IncomeSourceModel> incomeSources = await _applicationContext.IncomeSources
        .ToIncomeSourceModel()
        .ToListAsync(cancellationToken);

        return incomeSources;
    }

    public async Task AddIncomeSourceAsync(IncomeSourceModel incomeSourceModel, CancellationToken cancellationToken = default)
    {
        IncomeSourceEntity incomeSourceEntity = new()
        {
            Description = incomeSourceModel.Description,
            OrganizationId = incomeSourceModel.Organization.Id
        };

        await _applicationContext.AddAsync(incomeSourceEntity, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateIncomeSourceAsync(IncomeSourceModel incomeSourceModel, CancellationToken cancellationToken = default)
    {
        IncomeSourceEntity incomeSourceEntity = await _applicationContext.IncomeSources.FirstAsync(source => source.Id == incomeSourceModel.Id, cancellationToken);

        incomeSourceEntity.Description = incomeSourceModel.Description;
        incomeSourceEntity.OrganizationId = incomeSourceModel.Organization.Id;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteIncomeSourceAsync(int id, CancellationToken cancellationToken = default)
    {
        await _applicationContext.IncomeSources
        .Where(source => source.Id == id)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}