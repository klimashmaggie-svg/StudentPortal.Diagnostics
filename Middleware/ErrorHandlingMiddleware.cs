using Microsoft.AspNetCore.Http;

namespace StudentPortal.Diagnostics.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        // Проверяем статус после выполнения следующих компонентов
        if (context.Response.StatusCode == StatusCodes.Status404NotFound)
        {
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync($"404 Not Found. Path: {context.Request.Path}");
        }
        else if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
        {
            context.Response.ContentType = "text/plain";
            await context.Response.WriteAsync("403 Forbidden. Invalid or missing token.");
        }
    }
}