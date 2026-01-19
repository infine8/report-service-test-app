using Microsoft.AspNetCore.Mvc;
using ReportService.Application.Services;
using ReportService.Domain.Interfaces;

namespace ReportService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportController(IReportGenService service, IReportFormatter reportFormatter) : ControllerBase
{
    [HttpGet("{year}/{month}")]
    public async Task<IActionResult> Download(int year, int month, CancellationToken cancellationToken)
    {
        var report = await service.GenerateReport(year, month, cancellationToken);
        var formattedReport = reportFormatter.FormatReport(report);

        var bytes = System.Text.Encoding.UTF8.GetBytes(formattedReport);
        await using var stream = new MemoryStream(bytes);

        return File(stream, "application/octet-stream", "report.txt");
    }
}