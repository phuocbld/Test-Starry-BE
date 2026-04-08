namespace PriceManagement.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message, string? details = null) : base(message)
    {
        Details = details;
    }

    public string? Details { get; }
}
