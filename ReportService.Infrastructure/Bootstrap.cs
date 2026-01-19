using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Npgsql;
using Polly;
using ReportService.Infrastructure.Services;

namespace ReportService.Infrastructure;

public static class Bootstrap
{
    public const string AccountingHttpClientName = "AccountingClient";

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddHttpClient(AccountingHttpClientName)
            .AddResilienceHandler("retry", builder =>
            {
                builder
                    .AddRetry(new HttpRetryStrategyOptions
                    {
                        MaxRetryAttempts = 3,
                        BackoffType = DelayBackoffType.Exponential,
                        Delay = TimeSpan.FromSeconds(1)
                    });
            });
            
        services.AddSingleton<NpgsqlDataSource>(sp =>
        {
            var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("EmployeeDatabase");

            return new NpgsqlDataSourceBuilder(connectionString).Build();
        });

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IAccountingService, AccountingService>();
        services.AddScoped<ISalaryService, SalaryService>();
        services.AddScoped<IReportFormatter, ReportFormatter>();

        return services;
    }
}