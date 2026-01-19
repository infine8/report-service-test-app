using ReportService.Domain.Entities;

namespace ReportService.Tests.Domain.Entities
{
    public class DepartmentTests
    {
        [Fact]
        public void Department_TotalSalary_Should_Calculate_Correct_Total()
        {
            var department = new Department
            {
                Employees =
                [
                    new Employee { Salary = 5000 },
                    new Employee { Salary = 6000 },
                    new Employee { Salary = 7000 }
                ]
            };

            var total = department.TotalSalary;

            Assert.Equal(18000, total); // 5000 + 6000 + 7000
        }

        [Fact]
        public void Department_TotalSalary_Should_Return_Zero_For_Empty_Department()
        {
            var department = new Department
            {
                Employees = []
            };

            var total = department.TotalSalary;

            Assert.Equal(0, total);
        }
    }
}
