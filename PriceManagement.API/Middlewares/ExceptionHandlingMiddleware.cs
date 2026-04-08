using System.Text.Json;
using PriceManagement.Application.Common.Exceptions;

namespace PriceManagement.API.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, details) = exception switch
        {
            ValidationException x => (StatusCodes.Status400BadRequest, x.Message, x.Details),
            NotFoundException x => (StatusCodes.Status404NotFound, x.Message, x.Details),
            ConflictException x => (StatusCodes.Status409Conflict, x.Message, x.Details),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", exception.Message)
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            message,
            details,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
