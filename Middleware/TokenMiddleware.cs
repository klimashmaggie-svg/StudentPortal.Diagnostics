using Microsoft.AspNetCore.Http;

namespace StudentPortal.Diagnostics.Middleware;

public class TokenMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _expectedToken;

    public TokenMiddleware(RequestDelegate next, string pattern)
    {
        _next = next;
        _expectedToken = pattern;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var token = context.Request.Query["token"].ToString();

        if (string.IsNullOrWhiteSpace(token) || token != _expectedToken)
        {
            
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(context);
    }
}