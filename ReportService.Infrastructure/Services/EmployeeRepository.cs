using Npgsql;

namespace ReportService.Infrastructure.Services;

public class EmployeeRepository(NpgsqlDataSource dataSource) : IEmployeeRepository
{
    public async Task<ICollection<Department>> GetActiveDepartments(CancellationToken cancellationToken)
    {
        var departments = new List<Department>();

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand("SELECT d.id, d.name FROM deps d WHERE d.active = true", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            departments.Add(new Department
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        return departments;
    }

    public async Task<ICollection<Employee>> GetEmployees(CancellationToken cancellationToken)
    {
        var employees = new List<Employee>();

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "SELECT e.name, e.inn, d.name as depName, d.id as depId FROM emps e LEFT JOIN deps d ON e.departmentid = d.id",
            connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            employees.Add(new Employee
            {
                Name = reader.GetString(0),
                Inn = reader.GetString(1),
                DepartmentName = reader.IsDBNull(2) ? null : reader.GetString(2),
                DepartmentId = reader.IsDBNull(3) ? null : reader.GetInt32(3)
            });
        }

        return employees;
    }
}