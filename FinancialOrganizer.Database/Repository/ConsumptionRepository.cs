using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Database.Repository;

public class ConsumptionRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IConsumptionRepository
{
    public async Task<ConsumptionModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        ConsumptionModel? consumption = await _applicationContext.Consumptions
        .ToConsumptionModel()
        .FirstOrDefaultAsync(consumption => consumption.Id == id, cancellationToken);

        return consumption;
    }

    public async Task<List<ConsumptionModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<ConsumptionModel> consumptions = await _applicationContext.Consumptions
        .ToConsumptionModel()
        .ToListAsync(cancellationToken);

        return consumptions;
    }

    public async Task AddConsumptionAsync(ConsumptionModel consumptionModel, CancellationToken cancellationToken = default)
    {
        ConsumptionEntity consumptionEntity = new()
        {
            Id = consumptionModel.Id,
            Price = consumptionModel.Price,
            Time = consumptionModel.Time,
            PaymentTypeId = consumptionModel.PaymentType.Id,
            ConsumptionTypeId = consumptionModel.ConsumptionType.Id,
            ProductId = consumptionModel.Product.Id,
            Count = consumptionModel.Count
        };

        await _applicationContext.AddAsync(consumptionEntity, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateConsumptionAsync(ConsumptionModel consumptionModel, CancellationToken cancellationToken = default)
    {
        ConsumptionEntity consumptionEntity = await _applicationContext.Consumptions.FirstAsync(consumption => consumption.Id == consumptionModel.Id, cancellationToken);

        consumptionEntity.Price = consumptionModel.Price;
        consumptionEntity.Time = consumptionModel.Time;
        consumptionEntity.PaymentTypeId = consumptionModel.PaymentType.Id;
        consumptionEntity.ConsumptionTypeId = consumptionModel.ConsumptionType.Id;
        consumptionEntity.ProductId = consumptionModel.Product.Id;
        consumptionEntity.Count = consumptionModel.Count;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteConsumptionAsync(int id, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Consumptions
        .Where(consumption => consumption.Id == id)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}