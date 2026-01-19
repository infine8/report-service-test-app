namespace ReportService.Domain.Interfaces;

public interface ISalaryService
{
    Task<int> GetEmployeeSalary(string inn, string buhCode, int year, int month, CancellationToken cancellationToken = default);
}