using PloeppsApi.Dtos.Reports;
using PloeppsApi.Services;

namespace PloeppsApi.Endpoints;

public static class ReportEndpoints
{
    public static RouteGroupBuilder MapReportEndpoints(
        this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/reports")
            .WithTags("Reports");

        group.MapGet("/daily", async (
            DateOnly date,
            IReportService service) =>
        {
            if (date == DateOnly.MaxValue)
            {
                return Results.Problem(
                    title: "Invalid report date",
                    statusCode: 400
                );
            }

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
