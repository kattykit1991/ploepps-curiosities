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
        // =========================
        // 1. WELCHER TAG?
        // =========================
        // UTC-Mitternacht bis zur nächsten UTC-Mitternacht. Der obere Rand ist exklusiv.
        var start = new DateTimeOffset(
            date.ToDateTime(TimeOnly.MinValue),
            TimeSpan.Zero
        );

        var end = start.AddDays(1); // Alles ab dieser Uhrzeit gehört in den nächsten Tagesbericht.

        // Filter als Abfrage merken. Das ist noch keine geladene Liste.
        var orders = _context.Orders
            .AsNoTracking()
            .Where(o =>
                o.CreatedAt >= start &&
                o.CreatedAt < end);

        // =========================
        // 2. NIBBS ZÄHLT UND RECHNET
        // =========================
        // CountAsync und SumAsync schicken zwei SQL-Abfragen. Die Zahlen kommen fertig aus dem Lager.
        var orderCount = await orders.CountAsync();

        var totalRevenue = await orders
            .SumAsync(o => o.TotalAmount); // Gespeicherte Bestellbeträge verwenden, inklusive damaliger Preise.

        // SQL-Spickzettel 👻 SelectMany legt alle Positionen des Tages zusammen.
        // GroupBy bildet pro Produkt einen Stapel, Sum zählt die Stücke je Stapel.
        // Erst in eine einfache Form projizieren, dort sortieren und begrenzen.
        // Damit kann EF Core die komplette Bestseller-Abfrage in SQL übersetzen.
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
            .ThenBy(p => p.ProductName) // Bei gleicher Stückzahl alphabetisch nach Produktname.
            .Take(3) // SQLite liefert höchstens drei Treffer zurück.
            .ToListAsync();

        // Erst NACH ToListAsync in TopProductDto umpacken. Berechnung, Reihenfolge und Top 3 sind schon fertig.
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
