namespace ReportService.Domain.Entities;

public class Employee
{
    public string Name { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public string BuhCode { get; set; } = string.Empty;
}