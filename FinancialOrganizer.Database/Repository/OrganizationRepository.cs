using Microsoft.EntityFrameworkCore;
using FinancialOrganizer.Core.Abstractions;
using FinancialOrganizer.Core.Models;
using FinancialOrganizer.Database.Data;
using FinancialOrganizer.Database.Data.Entities;
using FinancialOrganizer.Database.Data.Projections.QueryExtencions;

namespace FinancialOrganizer.Database.Repository;

public class OrganizationRepository(ApplicationContext applicationContext) : BaseRepository(applicationContext), IOrganizationRepository
{
    public async Task<OrganizationModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        OrganizationModel? organization = await _applicationContext.Organizations
       .ToOrganizationModel()
       .FirstOrDefaultAsync(organization => organization.Id == id, cancellationToken);

        return organization;
    }

    public async Task<OrganizationModel?> GetByNameAsync(string organizationName, CancellationToken cancellationToken = default)
    {
        OrganizationModel? organization = await _applicationContext.Organizations
       .ToOrganizationModel()
       .FirstOrDefaultAsync(organization => organization.Name == organizationName, cancellationToken);

        return organization;
    }

    public async Task<List<OrganizationModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<OrganizationModel> organizations = await _applicationContext.Organizations
        .ToOrganizationModel()
        .ToListAsync(cancellationToken);

        return organizations;
    }

    public async Task AddOrganizationAsync(string organizationName, string? organizationDescription, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Organizations.AddAsync(new OrganizationEntity { Name = organizationName, Description= organizationDescription }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddOrganizationAsync(OrganizationModel organization, CancellationToken cancellationToken = default)
    {
        await _applicationContext.Organizations.AddAsync(new OrganizationEntity { Name = organization.Name, Description = organization.Description }, cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateOrganizationAsync(OrganizationModel organizationModel, CancellationToken cancellationToken = default)
    {
        OrganizationEntity organizationEntity = await _applicationContext.Organizations
        .FirstAsync(organization => organization.Id == organizationModel.Id, cancellationToken);

        organizationEntity.Name = organizationModel.Name;
        organizationEntity.Description = organizationModel.Description;

        await _applicationContext.SaveChangesAsync(cancellationToken);   
    }

    public async Task DeleteOrganizationAsync(int organizationId, CancellationToken cancellationToken = default )
    {
        await _applicationContext.Organizations
        .Where(organization => organization.Id == organizationId)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteOrganizationAsync(string organizationName, CancellationToken cancellationToken = default    )
    {
        await _applicationContext.Organizations
        .Where(organization => organization.Name == organizationName)
        .ExecuteDeleteAsync(cancellationToken);

        await _applicationContext.SaveChangesAsync(cancellationToken);
    }
}