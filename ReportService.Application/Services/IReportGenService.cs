using ReportService.Domain.Entities;

namespace ReportService.Application.Services
{
    public interface IReportGenService
    {
        Task<Report> GenerateReport(int year, int month, CancellationToken cancellationToken = default);
    }
}
