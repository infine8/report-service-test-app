using ReportService.Domain.Entities;

namespace ReportService.Domain.Interfaces;

public interface IEmployeeRepository
{
    Task<ICollection<Department>> GetActiveDepartments(CancellationToken cancellationToken = default);
    Task<ICollection<Employee>> GetEmployees(CancellationToken cancellationToken = default);
}