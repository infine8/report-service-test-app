using ReportService.Domain.Entities;
using ReportService.Infrastructure.Services;

namespace ReportService.Tests.Infrastructure.Services;

public class ReportFormatterTests
{
    [Fact]
    public void FormatReport_Should_Return_Formatted_Report_String()
    {
        var formatter = new ReportFormatter();
        var report = new Report
        {
            Title = "January 2023",
            Departments =
            [
                new Department
                {
                    Name = "Finance Department",
                    Employees =
                    [
                        new Employee { Name = "John Smith", Salary = 3500 },
                        new Employee { Name = "Robert Johnson", Salary = 3250 },
                        new Employee { Name = "Michael Williams", Salary = 4000 },
                        new Employee { Name = "David Brown", Salary = 4500 },
                    ]
                },
                new Department
                {
                    Name = "Accounting",
                    Employees =
                    [
                        new Employee { Name = "William Davis", Salary = 2500 },
                        new Employee { Name = "Thomas Miller", Salary = 2750 },
                        new Employee { Name = "Charles Wilson", Salary = 1750 }
                    ]
                },
                new Department
                {
                    Name = "IT Department",
                    Employees = [
                        new Employee { Name = "James Anderson", Salary = 4500 },
                        new Employee { Name = "Daniel Thompson", Salary = 6000 },
                        new Employee { Name = "Christopher Martinez", Salary = 5500 },
                        new Employee { Name = "Andrew Taylor", Salary = 6000 },
                    ]
                }
            ]
        };

        var result = formatter.FormatReport(report);

        Assert.Contains("January 2023", result);

        Assert.Contains("Finance Department", result);
        Assert.Contains("John Smith", result);
        Assert.Contains("Robert Johnson", result);
        Assert.Contains("Michael Williams", result);
        Assert.Contains("David Brown", result);

        Assert.Contains("Accounting", result);
        Assert.Contains("William Davis", result);
        Assert.Contains("Thomas Miller", result);
        Assert.Contains("Charles Wilson", result);

        Assert.Contains("IT Department", result);
        Assert.Contains("James Anderson", result);
        Assert.Contains("Daniel Thompson", result);
        Assert.Contains("Christopher Martinez", result);
        Assert.Contains("Andrew Taylor", result);

        Assert.Contains("Total for department:", result);
        Assert.DoesNotContain("Total for no department:", result);
        Assert.Contains("Total for company:", result);
    }

    [Fact]
    public void FormatReport_Should_Return_Formatted_Report_String_With_No_Department_Employees()
    {
        var formatter = new ReportFormatter();
        var report = new Report
        {
            Title = "January 2023",
            Departments =
            [
                new Department
                {
                    Name = "Finance Department",
                    Employees =
                    [
                        new Employee { Name = "John Smith", Salary = 3500 },
                        new Employee { Name = "Robert Johnson", Salary = 3250 },
                        new Employee { Name = "Michael Williams", Salary = 4000 },
                        new Employee { Name = "David Brown", Salary = 4500 },
                    ]
                },
                new Department
                {
                    Name = "Accounting",
                    Employees =
                    [
                        new Employee { Name = "William Davis", Salary = 2500 },
                        new Employee { Name = "Thomas Miller", Salary = 2750 },
                        new Employee { Name = "Charles Wilson", Salary = 1750 }
                    ]
                },
            ],
            NoDepartmentEmployees =
            [
                new Employee { Name = "William Davis", Salary = 2500 },
                new Employee { Name = "Thomas Miller", Salary = 2750 },
                new Employee { Name = "Charles Wilson", Salary = 1750 }
            ]
        };

        var result = formatter.FormatReport(report);

        Assert.Contains("January 2023", result);

        Assert.Contains("Finance Department", result);
        Assert.Contains("John Smith", result);
        Assert.Contains("Robert Johnson", result);
        Assert.Contains("Michael Williams", result);
        Assert.Contains("David Brown", result);

        Assert.Contains("Accounting", result);
        Assert.Contains("William Davis", result);
        Assert.Contains("Thomas Miller", result);
        Assert.Contains("Charles Wilson", result);

        Assert.Contains("No department", result);
        Assert.Contains("William Davis", result);
        Assert.Contains("Thomas Miller", result);
        Assert.Contains("Charles Wilson", result);

        Assert.Contains("Total for department:", result);
        Assert.Contains("Total for no department:", result);
        Assert.Contains("Total for company:", result);
    }


    [Fact]
    public void FormatReport_Should_Handle_Empty_Report()
    {
        var formatter = new ReportFormatter();
        var report = new Report
        {
            Title = "January 2023",
            Departments = []
        };

        var result = formatter.FormatReport(report);

        Assert.Contains("January 2023", result);
        Assert.Contains("Total for company: €0.00", result);
    }
}