using System.Text;
using System.Text.Json;
using ReportService.Application;

namespace ReportService.Infrastructure.Services;

public class SalaryService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : ISalaryService
{
    private readonly string _baseUrl = configuration["ExternalServices:SalaryServiceBaseUrl"]
                                       ?? throw new ArgumentNullException(nameof(configuration));

    private readonly HttpClient _httpClient = httpClientFactory.CreateClient(Bootstrap.AccountingHttpClientName);

    public async Task<int> GetEmployeeSalary(string inn, string buhCode, int year, int month, CancellationToken cancellationToken)
    {
        Guards.ValidateInn(inn);
        Guards.ValidateBuhCode(buhCode);
        Guards.ValidateYearMonth(year, month);

        var url = $"{_baseUrl}/api/empcode/{year}/{month}/{inn}";
        var json = JsonSerializer.Serialize(new { buhCode });
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);
        return (int) decimal.Parse(responseText);
    }
}