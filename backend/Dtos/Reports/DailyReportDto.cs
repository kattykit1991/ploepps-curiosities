namespace PloeppsApi.Dtos.Reports;

// Nibbs’ Tageszettel mit UTC-Datum, Zahl der Bestellungen, Umsatz und bis zu drei Bestsellern.
public record DailyReportDto(
    DateOnly Date,
    int OrderCount,
    decimal TotalRevenue,
    List<TopProductDto> TopProducts
);
