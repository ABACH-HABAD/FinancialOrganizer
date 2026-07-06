using FinancialOrganizer.Database.Data;

namespace FinancialOrganizer.Database.Repository;

public abstract class BaseRepository(ApplicationContext applicationContext)
{
    protected ApplicationContext _applicationContext = applicationContext;
}