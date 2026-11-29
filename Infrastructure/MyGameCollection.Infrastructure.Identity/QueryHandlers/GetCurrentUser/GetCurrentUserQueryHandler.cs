using Microsoft.EntityFrameworkCore;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Queries.GetCurrentUser;

namespace MyGameCollection.Infrastructure.Identity.QueryHandlers.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly AccountsDbContext _db;
    private readonly IUserContext _userContext;

    public GetCurrentUserQueryHandler(AccountsDbContext db, IUserContext userContext)
    {
        _db = db;
        _userContext = userContext;
    }

    public async Task<CurrentUserDto> HandleAsync(GetCurrentUserQuery query, CancellationToken ct = default)
    {
        var userId = _userContext.UserId;
        var isAdmin = _userContext.IsAdmin;

        return await _db.Users.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new CurrentUserDto
            {
                UserId = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email!,
                IsAdmin = isAdmin
            })
            .SingleOrDefaultAsync(ct)
            ?? throw new UnauthorizedAccessException("Your account no longer exists.");
    }
}
