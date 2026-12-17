using PloeppsApi.Dtos.Reports;

namespace PloeppsApi.Services;

public interface IReportService
{
    Task<DailyReportDto> GetDailyReportAsync(DateOnly date);
}
