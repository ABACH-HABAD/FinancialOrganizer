using Microsoft.Extensions.DependencyInjection;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Test.Fixtures.SubstituteServices;

public class ScopeService(IServiceProvider serviceProvider) : IScopeService
{
    public IServiceScope CreateScope()
    {
        return serviceProvider.CreateScope();
    }
}