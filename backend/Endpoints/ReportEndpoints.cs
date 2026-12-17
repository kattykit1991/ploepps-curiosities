using PloeppsApi.Dtos.Reports;
using PloeppsApi.Services;

namespace PloeppsApi.Endpoints;

public static class ReportEndpoints
{
    public static RouteGroupBuilder MapReportEndpoints(
        this IEndpointRouteBuilder routes)
    {
        // Tagesbericht als eigene Route Group. Der Tag sortiert sie auch in OpenAPI ein.
        var group = routes.MapGroup("/reports")
            .WithTags("Reports");

        // Beispiel: GET /reports/daily?date=2026-12-17. ASP.NET bindet das Datum als DateOnly.
        group.MapGet("/daily", async (
            DateOnly date,
            IReportService service) =>
        {
            // Fürs UTC-Zeitfenster braucht Nibbs noch den Folgetag. Nach dem Maximaldatum wäre mathematisch BONK.
            if (date == DateOnly.MaxValue)
            {
                return Results.Problem(
                    title: "Invalid report date",
                    statusCode: 400
                );
            }

            // Nibbs zählt, summiert und sortiert. Floof reicht das fertige Formular mit 200 zurück.
            var report = await service.GetDailyReportAsync(date);

            return Results.Ok(report);
        })
        .WithName("GetDailyReport")
        .WithSummary("Retrieve daily sales statistics")
        .Produces<DailyReportDto>(200)
        .ProducesProblem(400);

        return group;
    }
}
