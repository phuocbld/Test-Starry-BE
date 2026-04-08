namespace PriceManagement.Application.Common.Exceptions;

public class ValidationException : AppException
{
    public ValidationException(string message, string? details = null) : base(message, details)
    {
    }
}
