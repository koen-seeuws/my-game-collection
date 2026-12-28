using MyGameCollection.Application.Abstractions.Commands.ChangeEmail;
using MyGameCollection.Application.Abstractions.Commands.ChangeName;
using MyGameCollection.Application.Abstractions.Commands.ChangePassword;
using MyGameCollection.Application.Abstractions.Commands.ChangePreferences;
using MyGameCollection.Application.Abstractions.Commands.CreateInvite;
using MyGameCollection.Application.Abstractions.Queries.GetCurrentUser;
using MyGameCollection.Application.Abstractions.Queries.GetInvites;
using MyGameCollection.Application.Abstractions.Queries.GetMyProfile;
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
        IsAdmin = user.IsAdmin,
        CapitaliseNames = user.CapitaliseNames
    };

    public static GetMyProfileResponse ToResponse(this GetMyProfileQueryReply profile) => new()
    {
        FirstName = profile.FirstName,
        LastName = profile.LastName,
        Email = profile.Email,
        UnconfirmedEmail = profile.UnconfirmedEmail,
        CanChangeEmail = profile.CanChangeEmail,
        CapitaliseNames = profile.CapitaliseNames
    };

    public static ChangeNameCommand ToCommand(this ChangeNameRequest request) => new()
    {
        FirstName = request.FirstName,
        LastName = request.LastName
    };

    public static ChangePreferencesCommand ToCommand(this ChangePreferencesRequest request) => new()
    {
        CapitaliseNames = request.CapitaliseNames
    };

    public static ChangeEmailCommand ToCommand(this ChangeEmailRequest request) => new()
    {
        Email = request.Email,
        Password = request.Password
    };

    public static ChangePasswordCommand ToCommand(this ChangePasswordRequest request) => new()
    {
        CurrentPassword = request.CurrentPassword,
        NewPassword = request.NewPassword
    };
}
