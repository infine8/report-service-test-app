namespace ReportService.Api.Common;

public static class Bootstrap
{
    public static IServiceCollection AddPresentationServices(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }
}