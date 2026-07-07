using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class PaymentTypeService(IValidator<PaymentTypeModel> validator, IPaymentTypeRepository paymentTypeRepository) : IPaymentTypeService
{
    private const int CashPaymentTypeId = 1;

    private readonly IValidator<PaymentTypeModel> _validator = validator;
    private readonly IPaymentTypeRepository _paymentTypeRepository = paymentTypeRepository;

    public async Task<DataResult<PaymentTypeModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            PaymentTypeModel? paymentType = await _paymentTypeRepository.GetByIdAsync(id, cancellationToken);

            if (paymentType != null) return DataResult<PaymentTypeModel>.Success(paymentType);
            else return DataResult<PaymentTypeModel>.Failure("Тип оплаты не найден", paymentType);
        }
        catch (Exception ex)
        {
            return DataResult<PaymentTypeModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<PaymentTypeModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<PaymentTypeModel> paymentTypes = await _paymentTypeRepository.GetAllAsync(cancellationToken);

            return DataResult<List<PaymentTypeModel>>.Success(paymentTypes);
        }
        catch (Exception ex)
        {
            return DataResult<List<PaymentTypeModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(PaymentTypeModel paymentType, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(paymentType);
            if (!validationResult.IsSuccess) return validationResult;

            await _paymentTypeRepository.AddPaymentTypeAsync(paymentType, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось создать тип оплаты");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(string paymnetTypeName, CancellationToken cancellationToken = default)
    {
        return await AddAsync(new PaymentTypeModel { Name = paymnetTypeName }, cancellationToken);
    }

    public async Task<ServiceResult> UpdateAsync(PaymentTypeModel paymentType, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(paymentType);
            if (!validationResult.IsSuccess) return validationResult;

            await _paymentTypeRepository.UpdatePaymentTypeAsync(paymentType, cancellationToken);
            return ServiceResult.Success();
        }
        catch (InvalidOperationException)
        {
            return ServiceResult.Failure("Неудалось обновить данные");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }
    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            if (id == CashPaymentTypeId) return ServiceResult.Failure("Нельзя удалить тип оплаты: Наличные");

            await _paymentTypeRepository.DeletePaymentTypeAsync(id, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DeleteOperationException)
        {
            return ServiceResult.Failure("Невозможно удалить!");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(PaymentTypeModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}