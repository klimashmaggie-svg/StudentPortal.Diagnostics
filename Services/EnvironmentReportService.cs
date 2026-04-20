using Microsoft.Extensions.Hosting;

namespace StudentPortal.Diagnostics.Services;

public class EnvironmentReportService : IEnvironmentReportService
{
    private readonly IWebHostEnvironment _env;

    public EnvironmentReportService(IWebHostEnvironment env) => _env = env;

    public string GetReport() => 
        $"EnvironmentName: {_env.EnvironmentName}\n" +
        $"ApplicationName: {_env.ApplicationName}\n" +
        $"ContentRootPath: {_env.ContentRootPath}\n" +
        $"WebRootPath: {_env.WebRootPath}";
}