namespace FinancialOrganizer.Core.Exceptions;

public class DeleteOperationException : Exception
{
    public DeleteOperationException() : base("Ошибка при удалении") { }
}