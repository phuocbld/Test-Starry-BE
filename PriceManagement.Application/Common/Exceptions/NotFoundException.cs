namespace PriceManagement.Application.Common.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string message, string? details = null) : base(message, details)
    {
    }
}
