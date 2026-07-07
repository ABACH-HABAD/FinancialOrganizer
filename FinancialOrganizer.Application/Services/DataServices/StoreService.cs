using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class StoreService(IValidator<StoreModel> validator, IStoreRepository storeRepository) : IStoreService
{
    private readonly IValidator<StoreModel> _validator = validator;
    private readonly IStoreRepository _storeRepository = storeRepository;

    public async Task<DataResult<StoreModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            StoreModel? store = await _storeRepository.GetByIdAsync(id, cancellationToken);

            if (store != null) return DataResult<StoreModel>.Success(store);
            else return DataResult<StoreModel>.Failure("Магазин не найден", store);

        }
        catch (Exception ex)
        {
            return DataResult<StoreModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<StoreModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<StoreModel> stores = await _storeRepository.GetAllAsync(cancellationToken);

            return DataResult<List<StoreModel>>.Success(stores);

        }
        catch (Exception ex)
        {
            return DataResult<List<StoreModel>>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<StoreModel>>> GetAllByRegionAsync(RegionModel regionModel, CancellationToken cancellationToken = default)
    {
        return await GetAllByRegionAsync(regionModel.Id, cancellationToken);
    }

    public async Task<DataResult<List<StoreModel>>> GetAllByRegionAsync(int regionId, CancellationToken cancellationToken = default)
    {
        try
        {
            List<StoreModel> stores = await _storeRepository.GetAllByRegionAsync(regionId, cancellationToken);

            return DataResult<List<StoreModel>>.Success(stores);

        }
        catch (Exception ex)
        {
            return DataResult<List<StoreModel>>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<StoreModel>>> GetAllByOrganizationAsync(OrganizationModel organizationModel, CancellationToken cancellationToken = default)
    {
        return await GetAllByRegionAsync(organizationModel.Id, cancellationToken);
    }

    public async Task<DataResult<List<StoreModel>>> GetAllByOrganizationAsync(int organizationId, CancellationToken cancellationToken = default)
    {
        try
        {
            List<StoreModel> stores = await _storeRepository.GetAllByOrganizationAsync(organizationId, cancellationToken);

            return DataResult<List<StoreModel>>.Success(stores);

        }
        catch (Exception ex)
        {
            return DataResult<List<StoreModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(StoreModel storeModel, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(storeModel);
            if (!validationResult.IsSuccess) return validationResult;

            await _storeRepository.AddStoreAsync(storeModel, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось добавить магазин");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(StoreModel storeModel, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(storeModel);
            if (!validationResult.IsSuccess) return validationResult;

            await _storeRepository.UpdateStoreAsync(storeModel, cancellationToken);
            return ServiceResult.Success();

        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Неудалось обновить данные");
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
            await _storeRepository.DeleteStoreAsync(id, cancellationToken);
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

    public async Task<ServiceResult> DeleteAsync(StoreModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}