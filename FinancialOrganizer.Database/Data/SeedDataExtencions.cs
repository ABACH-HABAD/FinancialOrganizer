using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Database.Data.Entities;

namespace FinancialOrganizer.Database.Data;

public static class SeedDataExtencions
{
    private static readonly List<PaymentTypeEntity> _paymentTypesToSeed =
    [
        new PaymentTypeEntity {Id = 1, Name = "Наличные"}
    ];

    private static readonly List<RegionEntity> _regionsToSeed =
    [
        new RegionEntity {Id = 1, Name = "Межрегиональный"}
    ];

    public static async Task SeedDataAsync(this ApplicationContext context, CancellationToken cancellationToken = default)
    {
        await context.Database.EnsureCreatedAsync(cancellationToken);

        await context.SeedRegionsAsync(cancellationToken);
        await context.SeedPaymentTypesAsync(cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedPaymentTypesAsync(this ApplicationContext context, CancellationToken cancellationToken = default)
    {
        foreach (PaymentTypeEntity entity in _paymentTypesToSeed)
        {
            PaymentTypeEntity? paymentTypeEntity = await context.PaymentTypes.FirstOrDefaultAsync(type => type.Id == entity.Id, cancellationToken);

            if (paymentTypeEntity == null)
            {
                await context.PaymentTypes.AddAsync(entity, cancellationToken);
            }
            else
            {
                paymentTypeEntity.Id = entity.Id;
                paymentTypeEntity.Name = entity.Name;
            }
        }
    }

    private static async Task SeedRegionsAsync(this ApplicationContext context, CancellationToken cancellationToken = default)
    {
        foreach (RegionEntity entity in _regionsToSeed)
        {
            RegionEntity? regionEntity = await context.Regions.FirstOrDefaultAsync(region => region.Id == entity.Id, cancellationToken);

            if (regionEntity == null)
            {
                await context.Regions.AddAsync(entity, cancellationToken);
            }
            else
            {
                regionEntity.Id = entity.Id;
                regionEntity.Name = entity.Name;
            }
        }
    }
}