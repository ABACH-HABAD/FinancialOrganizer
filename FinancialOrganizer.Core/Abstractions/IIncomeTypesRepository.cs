namespace FinancialOrganizer.Core.Abstractions;

public interface IIncomeTypesRepository
{
    public Task AddIncomeTypeAsync(string incomeType, CancellationToken cancellationToken = default);
}