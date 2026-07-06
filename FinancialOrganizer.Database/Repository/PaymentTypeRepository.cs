using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Database.Repository;

public class PaymentTypeRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IPaymentTypeRepository
{
    public async Task<PaymentTypeModel?> GetByIdAsync(int paymentTypeId, CancellationToken cancellationToken = default)
    {
        PaymentTypeModel? type = await _applicationContext.PaymentTypes
        .ToPaymentTypeModel()
        .FirstOrDefaultAsync(type => type.Id == paymentTypeId, cancellationToken);

        return type;
    }

    public async Task<PaymentTypeModel?> GetByNameAsync(string paymentTypeName, CancellationToken cancellationToken = default)
    {
        PaymentTypeModel? type = await _applicationContext.PaymentTypes
        .ToPaymentTypeModel()
        .FirstOrDefaultAsync(type => type.Name == paymentTypeName, cancellationToken);

        return type;
    }

    public async Task<List<PaymentTypeModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<PaymentTypeModel> types = await _applicationContext.PaymentTypes
        .ToPaymentTypeModel()
        .ToListAsync(cancellationToken);

        return types;
    }

    public async Task AddPaymentTypeAsync(PaymentTypeModel paymentType, CancellationToken cancellationToken = default)
    {
        await _applicationContext.PaymentTypes.AddAsync(new PaymentTypeEntity { Name = paymentType.Name }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdatePaymentTypeAsync(PaymentTypeModel paymentTypeModel, CancellationToken cancellationToken = default)
    {
        PaymentTypeEntity paymentTypeEntity = await _applicationContext.PaymentTypes.FirstAsync(type => type.Id == paymentTypeModel.Id, cancellationToken);

        paymentTypeEntity.Name = paymentTypeModel.Name;

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeletePaymentTypeAsync(int paymentTypeId, CancellationToken cancellationToken = default)
    {
        await _applicationContext.PaymentTypes
        .Where(type => type.Id == paymentTypeId)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}