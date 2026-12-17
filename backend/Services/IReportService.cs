using PloeppsApi.Dtos.Reports;

namespace PloeppsApi.Services;

// Floof gibt nur den Kalendertag weiter. Nibbs verspricht einen Tageszettel, auch bei null Verkäufen.
public interface IReportService
{
    Task<DailyReportDto> GetDailyReportAsync(DateOnly date); // DateOnly hat bewusst keine Uhrzeit.
}
