using System.Data;
using Microsoft.Extensions.Logging;
using Moq;
using ReportService.Application.Services;
using ReportService.Domain.Entities;
using ReportService.Domain.Interfaces;

namespace ReportService.Tests.Application.Services;

public class ReportServiceTests
{
    [Fact]
    public async Task GenerateReportAsync_Should_Return_Report_With_Correct_Data()
    {
        var employeeRepositoryMock = new Mock<IEmployeeRepository>();
        var accountingServiceMock = new Mock<IAccountingService>();
        var salaryServiceMock = new Mock<ISalaryService>();
        var loggerMock = new Mock<ILogger<ReportGenService>>();

        var departments = new List<Department>
        {
            new() { Id = 1, Name = "Finance" },
            new() { Id = 2, Name = "IT" }
        };

        var employees = new List<Employee>
        {
            new() { Name = "John Smith", Inn = "123", DepartmentName = "Finance", DepartmentId = 1 },
            new() { Name = "Robert Johnson", Inn = "456", DepartmentName = "Finance", DepartmentId = 1 },
            new() { Name = "Thomas Miller", Inn = "789", DepartmentName = "IT", DepartmentId = 2 },
            new() { Name = "James Bond", Inn = "007" },
        };

        employeeRepositoryMock.Setup(x => x.GetActiveDepartments(CancellationToken.None)).ReturnsAsync(departments);
        employeeRepositoryMock.Setup(x => x.GetEmployees(CancellationToken.None)).ReturnsAsync(employees);

        accountingServiceMock.Setup(x => x.GetEmployeeCode(It.IsAny<string>(), CancellationToken.None))
            .ReturnsAsync("BUH_CODE");

        salaryServiceMock.Setup(x => x.GetEmployeeSalary(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), CancellationToken.None))
            .ReturnsAsync(5000);

        var reportService = new ReportGenService(
            employeeRepositoryMock.Object,
            accountingServiceMock.Object,
            salaryServiceMock.Object,
            loggerMock.Object);

        var result = await reportService.GenerateReport(2023, 1, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("January 2023", result.Title);
        Assert.Equal(2, result.Departments.Count);
        Assert.Equal(5000, result.TotalNoDepartmentSalary);
        Assert.Equal(20000, result.TotalSalary);
    }

    [Fact]
    public async Task GenerateReportAsync_Should_Handle_Exceptions_Gracefully()
    {
        var employeeRepositoryMock = new Mock<IEmployeeRepository>();
        var accountingServiceMock = new Mock<IAccountingService>();
        var salaryServiceMock = new Mock<ISalaryService>();
        var loggerMock = new Mock<ILogger<ReportGenService>>();

        employeeRepositoryMock.Setup(x => x.GetActiveDepartments(CancellationToken.None))
            .ThrowsAsync(new DataException("Database error"));

        employeeRepositoryMock.Setup(x => x.GetEmployees(CancellationToken.None))
            .ThrowsAsync(new DataException("Database error"));

        var reportService = new ReportGenService(
            employeeRepositoryMock.Object,
            accountingServiceMock.Object,
            salaryServiceMock.Object,
            loggerMock.Object);

        await Assert.ThrowsAsync<DataException>(() => reportService.GenerateReport(2023, 1, CancellationToken.None));
    }
}