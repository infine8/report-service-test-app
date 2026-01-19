namespace ReportService.Domain.Entities;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Employee> Employees { get; set; } = [];

    public decimal TotalSalary => Employees.Sum(e => e.Salary);
}