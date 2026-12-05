using ApplicationMesApi.Services;

namespace ApplicationMesApi.Middleware;

public sealed class UserHeaderMiddleware
{
    public const string HeaderName = "X-User";
    public const string DefaultUsername = "SystemAdmin";

    private readonly RequestDelegate _next;

    public UserHeaderMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var headerValue = context.Request.Headers[HeaderName].FirstOrDefault();

        if (string.IsNullOrWhiteSpace(headerValue))
        {
            context.Request.Headers[HeaderName] = DefaultUsername;
        }

        await _next(context);
    }
}
