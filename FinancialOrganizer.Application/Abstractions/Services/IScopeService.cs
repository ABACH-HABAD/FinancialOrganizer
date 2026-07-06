using Microsoft.Extensions.DependencyInjection;

namespace FinancialOrganizer.Application.Abstractions.Services;

public interface IScopeService
{
    public IServiceScope CreateScope();
}