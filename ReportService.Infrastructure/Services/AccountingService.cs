using ReportService.Application;

namespace ReportService.Infrastructure.Services;

public class AccountingService(
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : IAccountingService
{
    private readonly string _baseUrl = configuration["ExternalServices:AccountingServiceBaseUrl"]
                                       ?? throw new ArgumentNullException(nameof(configuration));

    private readonly HttpClient _httpClient = httpClientFactory.CreateClient(Bootstrap.AccountingHttpClientName);

    public async Task<string> GetEmployeeCode(string inn, CancellationToken cancellationToken)
    {
        Guards.ValidateInn(inn);

        var response = await _httpClient.GetAsync($"{_baseUrl}/api/inn/{inn}", cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}