using Microsoft.Extensions.DependencyInjection;
using ReportService.Application.Services;

namespace ReportService.Application
{
    public static class Bootstrap
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IReportGenService, ReportGenService>();
            return services;
        }
    }
}
