using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGameCollection.Application.Abstractions.Queries.GetUsers;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Infrastructure.Identity;
using MyGameCollection.Presentation.Contracts.Users;
using MyGameCollection.Presentation.Server.Api.Mapping;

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
    public async Task<IReadOnlyList<GetUsersResponse>> GetUsers(CancellationToken cancellationToken) =>
        (await _dispatcher.QueryAsync(new GetUsersQuery(), cancellationToken)).Select(user => user.ToResponse()).ToList();
}
