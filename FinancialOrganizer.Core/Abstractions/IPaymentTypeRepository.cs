using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IPaymentTypeRepository
{
    public Task<PaymentTypeModel?> GetByIdAsync(int paymentTypeId, CancellationToken cancellationToken = default);
    public Task<PaymentTypeModel?> GetByNameAsync(string paymentTypeName, CancellationToken cancellationToken = default);
    public Task<List<PaymentTypeModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddPaymentTypeAsync(PaymentTypeModel paymentType, CancellationToken cancellationToken = default);

    public Task UpdatePaymentTypeAsync(PaymentTypeModel paymentType, CancellationToken cancellationToken = default);

    public Task DeletePaymentTypeAsync(int paymentTypeId, CancellationToken cancellationToken = default);
}