using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;

namespace FinancialOrganizer.Application.Services.DataServices;

public class RegionService(IValidator<RegionModel> validator, IRegionRepository regionRepository) : IRegionService
{
    private readonly IValidator<RegionModel> _validator = validator;
    private readonly IRegionRepository _regionRepository = regionRepository;

    public async Task<DataResult<RegionModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            RegionModel? region = await _regionRepository.GetByIdAsync(id, cancellationToken);

            if (region != null) return DataResult<RegionModel>.Success(region);
            else return DataResult<RegionModel>.Failure("Данные получить не удалось", region);

        }
        catch (Exception ex)
        {
            return DataResult<RegionModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<RegionModel>> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            RegionModel? region = await _regionRepository.GetByNameAsync(name, cancellationToken);

            if (region != null) return DataResult<RegionModel>.Success(region);
            else return DataResult<RegionModel>.Failure("Данные получить не удалось", region);

        }
        catch (Exception ex)
        {
            return DataResult<RegionModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<RegionModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<RegionModel> regions = await _regionRepository.GetAllAsync(cancellationToken);

            return DataResult<List<RegionModel>>.Success(regions);

        }
        catch (Exception ex)
        {
            return DataResult<List<RegionModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(string name, CancellationToken cancellationToken = default)
    {
        return await AddAsync(new RegionModel { Name = name }, cancellationToken);
    }

    public async Task<ServiceResult> AddAsync(RegionModel region, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(region);
            if (!validationResult.IsSuccess) return validationResult;

            await _regionRepository.AddRegionAsync(region.Name, cancellationToken);
            return ServiceResult.Success();

        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(int id, string name, CancellationToken cancellationToken = default)
    {
        return await UpdateAsync(new RegionModel { Id = id, Name = name }, cancellationToken);
    }

    public async Task<ServiceResult> UpdateAsync(RegionModel region, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult validationResult = _validator.Validate(region);
            if (!validationResult.IsSuccess) return validationResult;

            await _regionRepository.UpdateRegionAsync(region, cancellationToken);
            return ServiceResult.Success();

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
            await _regionRepository.DeleteRegionAsync(id, cancellationToken);
            return ServiceResult.Success();

        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(string name, CancellationToken cancellationToken = default)
    {
        try
        {
            await _regionRepository.DeleteRegionAsync(name, cancellationToken);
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

    public async Task<ServiceResult> DeleteAsync(RegionModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}