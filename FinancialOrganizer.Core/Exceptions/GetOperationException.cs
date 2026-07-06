namespace FinancialOrganizer.Core.Exceptions;

public class GetOperationException : Exception
{
    public GetOperationException() : base("Ошибка при получении данных") { }
}