using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class ConsumptionTypeRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IConsumptionTypeRepository
{
    public async Task<ConsumptionTypeModel?> GetByIdAsync(int consumptionTypeId, CancellationToken cancellationToken = default)
    {
        ConsumptionTypeModel? consumptionType = await _applicationContext.ConsumptionTypes
        .ToConsumptionTypeModels()
        .FirstOrDefaultAsync(type => type.Id == consumptionTypeId, cancellationToken);

        return consumptionType;
    }

    public async Task<ConsumptionTypeModel?> GetByNameAsync(string consumptionTypeName, CancellationToken cancellationToken = default)
    {
        ConsumptionTypeModel? consumptionType = await _applicationContext.ConsumptionTypes
        .ToConsumptionTypeModels()
        .FirstOrDefaultAsync(type => type.Name == consumptionTypeName, cancellationToken);

        return consumptionType;
    }

    public async Task<List<ConsumptionTypeModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<ConsumptionTypeModel> consumptionTypes = await _applicationContext.ConsumptionTypes
        .ToConsumptionTypeModels()
        .ToListAsync(cancellationToken);

        return consumptionTypes;
    }
    public async Task AddConsumptionTypeAsync(string consumptionTypeName, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ConsumptionTypes.AddAsync(new ConsumptionTypeEntity { Name = consumptionTypeName }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddConsumptionTypeAsync(ConsumptionTypeModel consumptionType, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ConsumptionTypes.AddAsync(new ConsumptionTypeEntity { Name = consumptionType.Name }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateConsumptionTypeAsync(ConsumptionTypeModel consumptionType, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ConsumptionTypes
        .Where(type => type.Id == consumptionType.Id)
        .ExecuteUpdateAsync(consumption => consumption.SetProperty(type => type.Name, consumptionType.Name), cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteConsumptionTypeAsync(int consumptionTypeId, CancellationToken cancellationToken = default)
    {
        await _applicationContext.ConsumptionTypes
        .Where(type => type.Id == consumptionTypeId)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}