using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetUsers;
using MyGameCollection.Infrastructure.Identity;

namespace MyGameCollection.Presentation.Server.Controllers;

/// <summary>The accounts of this collection; administrators only.</summary>
[ApiController]
[Authorize(Roles = AccountRoles.Admin)]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUseCaseDispatcher _dispatcher;

    public UsersController(IUseCaseDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public Task<IReadOnlyList<UserDto>> GetUsers(CancellationToken cancellationToken) =>
        _dispatcher.QueryAsync(new GetUsersQuery(), cancellationToken);
}
