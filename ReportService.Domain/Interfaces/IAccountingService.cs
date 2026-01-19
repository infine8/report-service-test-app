namespace ReportService.Domain.Interfaces;

public interface IAccountingService
{
    Task<string> GetEmployeeCode(string inn, CancellationToken cancellationToken = default);
}