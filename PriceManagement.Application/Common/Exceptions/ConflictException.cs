namespace PriceManagement.Application.Common.Exceptions;

public class ConflictException : AppException
{
    public ConflictException(string message, string? details = null) : base(message, details)
    {
    }
}
