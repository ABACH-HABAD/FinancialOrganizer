namespace FinancialOrganizer.Core.Exceptions;

public class UpdateOperationException : Exception
{
    public UpdateOperationException() : base("Ошибка при обновлении данных") { }
}