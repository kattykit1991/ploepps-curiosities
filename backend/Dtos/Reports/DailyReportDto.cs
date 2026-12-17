namespace PloeppsApi.Dtos.Reports;

// KAT: Nibbs' daily sales report.
public record DailyReportDto(
    DateOnly Date,
    int OrderCount,
    decimal TotalRevenue,
    List<TopProductDto> TopProducts
);
