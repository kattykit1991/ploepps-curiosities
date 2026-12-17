using Microsoft.EntityFrameworkCore;
using PloeppsApi.Data;
using PloeppsApi.Dtos.Reports;

namespace PloeppsApi.Services;

public class ReportService : IReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DailyReportDto> GetDailyReportAsync(
        DateOnly date)
    {
        // KAT: Define the beginning and end of the selected UTC day.
        var start = new DateTimeOffset(
            date.ToDateTime(TimeOnly.MinValue),
            TimeSpan.Zero
        );

        var end = start.AddDays(1);

        var orders = _context.Orders
            .AsNoTracking()
            .Where(o =>
                o.CreatedAt >= start &&
                o.CreatedAt < end);

        // KAT: Let the database calculate the daily statistics.
        var orderCount = await orders.CountAsync();

        var totalRevenue = await orders
            .SumAsync(o => o.TotalAmount);

        // KAT: Group, calculate and sort before creating the DTOs.
        // This allows EF Core to translate the query into SQL.
        var topProductData = await orders
            .SelectMany(o => o.Items)
            .GroupBy(i => new
            {
                i.ProductId,
                i.Product.Name
            })
            .Select(g => new
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                Quantity = g.Sum(i => i.Quantity)
            })
            .OrderByDescending(p => p.Quantity)
            .ThenBy(p => p.ProductName)
            .Take(3)
            .ToListAsync();

        // KAT: Convert the calculated results into response DTOs.
        var topProducts = topProductData
            .Select(p => new TopProductDto(
                p.ProductId,
                p.ProductName,
                p.Quantity
            ))
            .ToList();

        return new DailyReportDto(
            date,
            orderCount,
            totalRevenue,
            topProducts
        );
    }
}
