using ReportService.Domain.Entities;

namespace ReportService.Domain.Interfaces;

public interface IReportFormatter
{
    string FormatReport(Report report);
}