using Microsoft.EntityFrameworkCore;

namespace FinancialOrganizerDataBaseClasses;

public class ApplicationContext(DataBaseConnectionString dataBaseConnectionString) : DbContext
{
    private readonly string _databaseConnectionString = dataBaseConnectionString.ConnectionString;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(_databaseConnectionString);
    }
}