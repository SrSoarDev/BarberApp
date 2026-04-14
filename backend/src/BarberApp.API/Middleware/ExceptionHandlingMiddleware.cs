using System.Text.Json;
using BarberApp.Application.Common.Exceptions;

namespace BarberApp.API.Middleware;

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
            _logger.LogError(ex, "An unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, response) = exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                (object)new { error = "Validation Error", details = validationException.Errors }
            ),
            NotFoundException notFoundException => (
                StatusCodes.Status404NotFound,
                (object)new { error = notFoundException.Message, details = (object?)null }
            ),
            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                (object)new { error = "Unauthorized", details = (object?)null }
            ),
            _ => (
                StatusCodes.Status500InternalServerError,
                (object)new { error = "An internal server error occurred.", details = (object?)null }
            )
        };

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
