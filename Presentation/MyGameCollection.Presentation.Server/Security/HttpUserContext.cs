using System.Security.Claims;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Infrastructure.Identity;

namespace MyGameCollection.Presentation.Server.Security;

/// <summary>Resolves the current user from the login cookie of the HTTP request being handled.</summary>
/// <remarks>
/// Works from any DI scope, including the per-use-case scopes the dispatcher creates, because
/// <see cref="IHttpContextAccessor"/> follows the request's async flow.
/// </remarks>
public sealed class HttpUserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpUserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserId =>
        (User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.NameIdentifier) : null)
        ?? throw new UnauthorizedAccessException("Sign in before working with your game collection.");

    public bool IsAdmin => User.Identity?.IsAuthenticated == true && User.IsInRole(AccountRoles.Admin);

    private ClaimsPrincipal User =>
        _httpContextAccessor.HttpContext?.User ?? new ClaimsPrincipal(new ClaimsIdentity());
}
