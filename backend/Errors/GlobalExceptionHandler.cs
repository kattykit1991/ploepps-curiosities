using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace PloeppsApi.Errors;

// ASP.NET ruft dieses Interface auf, wenn ein Request mit einer Exception abbricht.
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
        // Der technische Fehler samt Stacktrace bleibt im Server-Log. Plöpp bekommt unten kurze, feste Texte.
        _logger.LogError(exception, "An API request failed.");

        // Die switch-Arme liefern drei Werte zusammen. Aus Exception-Typ und Ursache wird eine HTTP-Antwort.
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

            // EF packt Providerfehler in DbUpdateException. SQLite meldet Fremdschlüssel mit 787
            // oder bei RESTRICT über seinen internen Trigger mit 1811. Beides geht hier als Konflikt raus.
            DbUpdateException
            {
                InnerException: SqliteException
                {
                    SqliteExtendedErrorCode: 787 or 1811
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

        // ProblemDetails gibt Floofs Fehlerzettel feste Felder. Instance zeigt auf die betroffene Route.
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

        return true; // Antwort ist geschrieben. Der nächste Handler braucht nichts mehr zu machen.
    }
}
