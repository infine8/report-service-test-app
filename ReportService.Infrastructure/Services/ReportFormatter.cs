namespace ReportService.Infrastructure.Services;

public class ReportFormatter : IReportFormatter
{
    private const string SeparatorLine = "---";

    public string FormatReport(Report report)
    {
        var separatorBlock = Environment.NewLine + SeparatorLine + Environment.NewLine;

        var content = report.Title + Environment.NewLine;

        foreach (var department in report.Departments)
        {
            content += separatorBlock;
            content += Environment.NewLine + department.Name + Environment.NewLine + Environment.NewLine;

            foreach (var employee in department.Employees)
            {
                var formattedSalary = employee.Salary.FormatToEurCurrency();
                content += $"{employee.Name} — {formattedSalary}" + Environment.NewLine;
            }

            var formattedDeptTotal = department.TotalSalary.FormatToEurCurrency();
            content += Environment.NewLine + $"Total for department: {formattedDeptTotal}" + Environment.NewLine;
        }

        if (report.NoDepartmentEmployees.Any())
        {
            content += separatorBlock;
            content += Environment.NewLine + "No department" + Environment.NewLine + Environment.NewLine;

            foreach (var noDepartmentEmployee in report.NoDepartmentEmployees)
            {
                var formattedSalary = noDepartmentEmployee.Salary.FormatToEurCurrency();
                content += $"{noDepartmentEmployee.Name} — {formattedSalary}" + Environment.NewLine;
            }

            var formattedNoDeptTotal = report.TotalNoDepartmentSalary.FormatToEurCurrency();
            content += Environment.NewLine + $"Total for no department: {formattedNoDeptTotal}" + Environment.NewLine;
        }

        content += separatorBlock;

        var formattedTotal = report.TotalSalary.FormatToEurCurrency();
        content += Environment.NewLine + $"Total for company: {formattedTotal}" + Environment.NewLine;

        return content;
    }
}