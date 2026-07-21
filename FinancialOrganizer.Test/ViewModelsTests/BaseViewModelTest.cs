using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Database.Data;

namespace FinancialOrganizer.Test.ViewModelsTests;

public abstract class BaseViewModelTest
{
    protected readonly DataBaseConnectionString _dataBaseConnectionString = null!;
    protected readonly ApplicationContext _context = null!;
    protected readonly IViewModel _viewModel = null!;
}