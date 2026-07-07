using FinancialOrganizer.Application.Abstractions.Services;
using FinancialOrganizer.Application.Services.Results;
using FinancialOrganizer.Application.Services.Validation;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Exceptions;
using FinancialOrganizer.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizer.Application.Services.DataServices;

public class OrganizationService(IValidator<OrganizationModel> validator, IOrganizationRepository organizationRepository) : IOrganizationService
{
    private readonly IOrganizationRepository _organizationRepository = organizationRepository;
    private readonly IValidator<OrganizationModel> _validator = validator;

    public async Task<DataResult<OrganizationModel>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            OrganizationModel? organization = await _organizationRepository.GetByIdAsync(id, cancellationToken);

            if (organization != null) return DataResult<OrganizationModel>.Success(organization);
            else return DataResult<OrganizationModel>.Failure("Организация не найдена", organization);
        }
        catch (Exception ex)
        {
            return DataResult<OrganizationModel>.Failure(ex.Message);
        }
    }

    public async Task<DataResult<List<OrganizationModel>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            List<OrganizationModel> organizationModels = await _organizationRepository.GetAllAsync(cancellationToken);

            return DataResult<List<OrganizationModel>>.Success(organizationModels);
        }
        catch (Exception ex)
        {
            return DataResult<List<OrganizationModel>>.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> AddAsync(OrganizationModel organization, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult vaidationResult = _validator.Validate(organization);
            if (!vaidationResult.IsSuccess) return vaidationResult;

            await _organizationRepository.AddOrganizationAsync(organization, cancellationToken);
            return ServiceResult.Success();
        }
        catch (DbUpdateException)
        {
            return ServiceResult.Failure("Не удалось создать организацию");
        }
        catch (Exception ex)
        {
            return ServiceResult.Failure(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(OrganizationModel organization, CancellationToken cancellationToken = default)
    {
        try
        {
            ValidationResult vaidationResult = _validator.Validate(organization);
            if (!vaidationResult.IsSuccess) return vaidationResult;

            await _organizationRepository.UpdateOrganizationAsync(organization, cancellationToken);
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
            await _organizationRepository.DeleteOrganizationAsync(id, cancellationToken);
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

    public async Task<ServiceResult> DeleteAsync(OrganizationModel data, CancellationToken cancellationToken = default)
    {
        return await DeleteAsync(data.Id, cancellationToken);
    }
}