using ReportService.Domain.Entities;

namespace ReportService.Tests.Domain.Entities;

public class ReportTests
{
    [Fact]
    public void Report_TotalSalary_Should_Calculate_Correct_Total()
    {
        var report = new Report
        {
            Departments =
            [
                new Department
                {
                    Employees =
                    [
                        new Employee { Salary = 5000 },
                        new Employee { Salary = 6000 }
                    ]
                },

                new Department
                {
                    Employees =
                    [
                        new Employee { Salary = 7000 },
                        new Employee { Salary = 8000 }
                    ]
                }
            ],
            NoDepartmentEmployees =
            [
                new Employee { Salary = 3500 },
                new Employee { Salary = 2000 }
            ]
        };

        var total = report.TotalSalary;

        Assert.Equal(31500, total); // 5000 + 6000 + 7000 + 8000 + 3500 + 2000
    }

    [Fact]
    public void Report_TotalSalary_Should_Return_Zero_For_Empty_Report()
    {
        var report = new Report();

        var total = report.TotalSalary;

        Assert.Equal(0, total);
    }
}