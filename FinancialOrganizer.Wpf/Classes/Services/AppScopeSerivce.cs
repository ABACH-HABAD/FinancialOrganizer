using Microsoft.Extensions.DependencyInjection;
using FinancialOrganizer.Application.Abstractions.Services;

namespace FinancialOrganizer.Wpf.Classes.Services;

public class AppScopeSerivce : IScopeService
{
    public IServiceScope CreateScope()
    {
        return App.Services.CreateScope();
    }
}