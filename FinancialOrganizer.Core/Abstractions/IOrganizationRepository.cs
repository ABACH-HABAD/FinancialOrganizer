using FinancialOrganizer.Core.Models;

namespace FinancialOrganizer.Core.Abstractions;

public interface IOrganizationRepository
{
    public Task<OrganizationModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<OrganizationModel?> GetByNameAsync(string organizationName, CancellationToken cancellationToken = default);
    public Task<List<OrganizationModel>> GetAllAsync(CancellationToken cancellationToken = default);

    public Task AddOrganizationAsync(string organizationName, string? organizationDescription, CancellationToken cancellationToken = default);
    public Task AddOrganizationAsync(OrganizationModel organization, CancellationToken cancellationToken = default);

    public Task UpdateOrganizationAsync(OrganizationModel organization, CancellationToken cancellationToken = default);

    public Task DeleteOrganizationAsync(int organizationId, CancellationToken cancellationToken = default);
    public Task DeleteOrganizationAsync(string organizationName, CancellationToken cancellationToken = default);
}