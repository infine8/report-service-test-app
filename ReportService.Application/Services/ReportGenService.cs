using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.Extensions.Logging;
using ReportService.Domain.Entities;
using ReportService.Domain.Interfaces;

namespace ReportService.Application.Services;

public class ReportGenService(
    IEmployeeRepository employeeRepository,
    IAccountingService accountingService,
    ISalaryService salaryService,
    ILogger<ReportGenService> logger)
    : IReportGenService
{
    private const int MaxDegreeOfEmployeeParallelism = 10;

    public async Task<Report> GenerateReport(int year, int month, CancellationToken cancellationToken)
    {
        Guards.ValidateYearMonth(year, month);

        var report = new Report
        {
            Title = $"{CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month)} {year}"
        };

        var employees = await employeeRepository.GetEmployees(cancellationToken);

        await EnrichEmployeeData(employees, year, month, cancellationToken);

        var departments = await employeeRepository.GetActiveDepartments(cancellationToken);

        foreach (var department in departments)
        {
            department.Employees = employees
                .Where(e => e.DepartmentId == department.Id)
                .ToList();
        }

        report.NoDepartmentEmployees = employees
            .Where(e => e.DepartmentId is null)
            .ToList();

        report.Departments.AddRange(departments);

        return report;
    }

    private async Task EnrichEmployeeData(ICollection<Employee> employees, int year, int month, CancellationToken cancellationToken)
    {
        var semaphore = new SemaphoreSlim(MaxDegreeOfEmployeeParallelism);

        var enrichEmployeeTasks = employees.Select(async employee =>
        {
            await semaphore.WaitAsync(cancellationToken);

            try
            {
                employee.BuhCode = await accountingService.GetEmployeeCode(employee.Inn, cancellationToken);
                employee.Salary = await salaryService.GetEmployeeSalary(employee.Inn, employee.BuhCode, year, month, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Error processing employee {EmployeeName}: {ExMessage}",
                    employee.Name,
                    ex.Message);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(enrichEmployeeTasks);
    }
}