using Microsoft.Extensions.DependencyInjection;

namespace StudentPortal.Diagnostics.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStudentPortalServices(this IServiceCollection services)
    {
        services.AddScoped<IDateTimeService, DateTimeService>();
        services.AddScoped<IEnvironmentReportService, EnvironmentReportService>();
        return services;
    }
}