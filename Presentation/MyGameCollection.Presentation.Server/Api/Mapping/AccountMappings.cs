using MyGameCollection.Application.Abstractions.Commands.CreateInvite;
using MyGameCollection.Application.Abstractions.Queries.GetCurrentUser;
using MyGameCollection.Application.Abstractions.Queries.GetInvites;
using MyGameCollection.Application.Abstractions.Queries.GetUsers;
using MyGameCollection.Presentation.Contracts.Account;
using MyGameCollection.Presentation.Contracts.Invites;
using MyGameCollection.Presentation.Contracts.Users;

namespace MyGameCollection.Presentation.Server.Api.Mapping;

/// <summary>Turns invite and account requests into commands, and their DTOs into responses.</summary>
internal static class AccountMappings
{
    public static CreateInviteCommand ToCommand(this CreateInviteRequest request) => new()
    {
        Note = request.Note,
        Email = request.Email,
        ValidFor = request.ValidFor
    };

    public static CreateInviteResponse ToResponse(this CreateInviteCommandReply invite) => new()
    {
        Token = invite.Token,
        ExpiresAt = invite.ExpiresAt,
        EmailError = invite.EmailError
    };

    public static GetInvitesResponse ToResponse(this GetInvitesQueryReply invite) => new()
    {
        Id = invite.Id,
        Note = invite.Note,
        Email = invite.Email,
        GrantsAdmin = invite.GrantsAdmin,
        CreatedBy = invite.CreatedBy,
        CreatedAt = invite.CreatedAt,
        ExpiresAt = invite.ExpiresAt,
        Status = invite.Status.Map<Contracts.Invites.InviteStatus>(),
        RedeemedBy = invite.RedeemedBy
    };

    public static GetUsersResponse ToResponse(this GetUsersQueryReply user) => new()
    {
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        IsAdmin = user.IsAdmin,
        CreatedAt = user.CreatedAt
    };

    public static GetCurrentUserResponse ToResponse(this GetCurrentUserQueryReply user) => new()
    {
        UserId = user.UserId,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        IsAdmin = user.IsAdmin
    };
}
