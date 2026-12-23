using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Queries.GetCurrentUser;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Infrastructure.Identity;
using MyGameCollection.Presentation.Contracts.Account;
using MyGameCollection.Presentation.Server.Api.Mapping;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The signed-in account. Signing in and registering are server-rendered pages, since they set the login cookie.</summary>
[ApiController]
[Authorize]
[Route("api/account")]
public sealed class AccountController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IUseCaseDispatcher dispatcher, ILogger<AccountController> logger)
    {
        _dispatcher = dispatcher;
        _logger = logger;
    }

    /// <summary>Who is signed in; 401 Unauthorized when nobody is.</summary>
    [HttpGet("me")]
    public async Task<GetCurrentUserResponse> GetCurrentUser(CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetCurrentUserQuery(), cancellationToken)).ToResponse();

    /// <summary>Removes the login cookie.</summary>
    /// <remarks>Not a use case: the cookie belongs to the web host, so this calls Identity's sign-in manager directly.</remarks>
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromServices] SignInManager<AppUser> signInManager)
    {
        await signInManager.SignOutAsync();
        _logger.LogInformation("User {UserId} signed out.", User.FindFirstValue(ClaimTypes.NameIdentifier));
        return NoContent();
    }
}
