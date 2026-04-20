using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentPortal.Diagnostics.Middleware;
using StudentPortal.Diagnostics.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Регистрация собственных сервисов
builder.Services.AddStudentPortalServices();

var app = builder.Build();



// 2. ErrorHandlingMiddleware: должен быть ПЕРВЫМ, чтобы видеть финальный StatusCode
app.UseMiddleware<ErrorHandlingMiddleware>();

// 3. Inline Use(): замер времени, оборачивает все последующие компоненты
app.Use(async (context, next) =>
{
    Console.WriteLine($"[Use] Начало обработки: {context.Request.Path}");
    await next(context);
    Console.WriteLine($"[Use] Завершение обработки: {context.Request.Path}");
});

// 4. UseWhen(): расширяет обработку при trace=true и ВОЗВРАЩАЕТ в основной pipeline
app.UseWhen(ctx => ctx.Request.Query.ContainsKey("trace") && ctx.Request.Query["trace"] == "true", appBuilder =>
{
    appBuilder.Use(async (context, next) =>
    {
        Console.WriteLine("[UseWhen] Trace активирован. Добавляю заголовок X-Debug-Trace.");
        context.Response.Headers["X-Debug-Trace"] = "true";
        await next(context);
    });
});

// 5. MapWhen(): терминальная ветка для format=plain (НЕ вызывает next)
app.MapWhen(ctx => ctx.Request.Query.ContainsKey("format") && ctx.Request.Query["format"] == "plain", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "text/plain";
        await context.Response.WriteAsync($"[MapWhen] Plain-text response for: {context.Request.Path}");
    });
});

// 6. Map("/tools"): вложенные маршруты
app.Map("/tools", toolsApp =>
{
    toolsApp.MapGet("/time", (IDateTimeService svc) => Results.Ok($"Time: {svc.GetTime()}"));
    toolsApp.MapGet("/date", (IDateTimeService svc) => Results.Ok($"Date: {svc.GetDate()}"));
    toolsApp.MapGet("/info", (IWebHostEnvironment env) => Results.Ok($"App Info: {env.ApplicationName} | {env.EnvironmentName}"));
});

// 7. Map("/secure"): защищенная ветка
app.Map("/secure", secureApp =>
{
    secureApp.UseToken("study2026"); // Проверка токена идет ДО терминального обработчика
    secureApp.MapGet("/report", () => Results.Ok("Secure Report: All diagnostics passed."));
});

// 8. Endpoint /env
app.MapGet("/env", (IEnvironmentReportService reportSvc) => 
    Results.Text(reportSvc.GetReport(), "text/plain"));

// 9. Endpoint /di/services (демонстрация коллекции сервисов)
var serviceDescriptors = builder.Services.ToList();
app.MapGet("/di/services", () =>
{
    var sb = new System.Text.StringBuilder();
    sb.AppendLine($"Total registered services: {serviceDescriptors.Count}\n");
    
    var limit = Math.Min(10, serviceDescriptors.Count);
    for (int i = 0; i < limit; i++)
    {
        var desc = serviceDescriptors[i];
        sb.AppendLine($"[{i}] Type: {desc.ServiceType.Name} | Lifetime: {desc.Lifetime} | Impl: {desc.ImplementationType?.Name ?? "Delegate/Instance"}");
    }
    return Results.Text(sb.ToString(), "text/plain");
});

// 10. Главная страница (фоллбэк)
app.MapGet("/", () => Results.Text(
    "<h1>StudentPortal.Diagnostics</h1><ul>" +
    "<li><a href='/tools/time'>/tools/time</a></li>" +
    "<li><a href='/tools/date'>/tools/date</a></li>" +
    "<li><a href='/tools/info'>/tools/info</a></li>" +
    "<li><a href='/secure/report'>/secure/report</a></li>" +
    "<li><a href='/env'>/env</a></li>" +
    "<li><a href='/di/services'>/di/services</a></li>" +
    "</ul>", "text/html"));

app.Run();