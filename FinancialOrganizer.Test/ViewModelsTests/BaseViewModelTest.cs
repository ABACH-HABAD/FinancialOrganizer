using FinancialOrganizer.Application.Abstractions.ViewModels;
using FinancialOrganizer.Database.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialOrganizer.Test.ViewModelsTests;

public abstract class BaseViewModelTest
{
    private readonly DataBaseConnectionString _dataBaseConnectionString;
    private readonly ApplicationContext _context;
    private readonly IViewModel _viewModel;
}