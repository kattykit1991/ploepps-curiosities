using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace PloeppsApi.Errors;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        // KAT: Log technical errors without exposing them to customers.
        _logger.LogError(exception, "An API request failed.");

        var (statusCode, title, detail) = exception switch
        {
            BadHttpRequestException badRequest => (
                badRequest.StatusCode,
                "Invalid request",
                "The request could not be processed."
            ),

            ArgumentException => (
                400,
                "Invalid request",
                "One or more request values are invalid."
            ),

            DbUpdateException
            {
                InnerException: SqliteException
                {
                    SqliteExtendedErrorCode: 787
                }
            } => (
                409,
                "Database conflict",
                "This operation conflicts with an existing record."
            ),

            _ => (
                500,
                "Internal server error",
                "An unexpected error occurred."
            )
        };

        httpContext.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken
        );

        return true;
    }
}
