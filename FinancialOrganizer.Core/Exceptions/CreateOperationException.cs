namespace FinancialOrganizer.Core.Exceptions;

public class CreateOperationException : Exception
{
    public CreateOperationException() : base("Ошибка при создании") { }
}