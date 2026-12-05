namespace ApplicationMesApi.Services;

public interface ICurrentUserService
{
    string Username { get; }
}

public sealed class CurrentUserService : ICurrentUserService
{
    public const string HeaderName = "X-User";
    public const string DefaultUsername = "SystemAdmin";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string Username
    {
        get
        {
            var headerValue = _httpContextAccessor.HttpContext?.Request.Headers[HeaderName].FirstOrDefault();

            return string.IsNullOrWhiteSpace(headerValue)
                ? DefaultUsername
                : headerValue.Trim();
        }
    }
}
