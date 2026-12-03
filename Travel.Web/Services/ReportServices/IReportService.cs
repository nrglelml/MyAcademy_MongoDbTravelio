using Travel.Web.DTOs.ReportDtos;

namespace Travel.Web.Services.ReportServices
{
    public interface IReportService
    {
        Task<ReportData?> GetAsync(string tourId, string? tourDateId, bool includeCancelled);
        MemoryStream BuildExcel(ReportData data);
        MemoryStream BuildPdf(ReportData data);
    }
}
