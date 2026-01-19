namespace ReportService.Domain.Entities;

public class Report
{
    public string Title { get; set; } = string.Empty;
    public List<Department> Departments { get; set; } = [];
    public List<Employee> NoDepartmentEmployees { get; set; } = [];

    public decimal TotalNoDepartmentSalary => NoDepartmentEmployees.Sum(e => e.Salary);
    public decimal TotalSalary => Departments.Sum(d => d.TotalSalary) + TotalNoDepartmentSalary;
}