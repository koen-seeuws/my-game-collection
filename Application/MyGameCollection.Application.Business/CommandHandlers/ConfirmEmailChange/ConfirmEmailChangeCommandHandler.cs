using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ConfirmEmailChange;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Abstractions.Services.Emails;
using MyGameCollection.Application.Business.Decorators;
using MyGameCollection.Application.Business.Emails;

namespace MyGameCollection.Application.Business.CommandHandlers.ConfirmEmailChange;

[NonTransactional]
public class ConfirmEmailChangeCommandHandler : ICommandHandler<ConfirmEmailChangeCommand, ConfirmEmailChangeCommandReply>
{
    private readonly IAccountService _accounts;
    private readonly IEmailService _emails;
    private readonly IUserContext _userContext;
    private readonly ILogger<ConfirmEmailChangeCommandHandler> _logger;

    public ConfirmEmailChangeCommandHandler(IAccountService accounts, IEmailService emails, IUserContext userContext,
        ILogger<ConfirmEmailChangeCommandHandler> logger)
    {
        _accounts = accounts;
        _emails = emails;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task<ConfirmEmailChangeCommandReply> HandleAsync(ConfirmEmailChangeCommand command, CancellationToken cancellationToken)
    {
        var userId = _userContext.UserId;
        var result = await _accounts.ConfirmEmailChangeAsync(userId, command.Token, cancellationToken);
        if (result.OldEmail is { } oldEmail)
            await TellOldAddressAsync(userId, oldEmail);

        return new ConfirmEmailChangeCommandReply { Errors = result.Errors };
    }

    /// <summary>
    /// So somebody finds out when it wasn't them. The email address is changed by now, whether or not this works, and also
    /// when the user doesn't wait for it.
    /// </summary>
    private async Task TellOldAddressAsync(string userId, string oldEmail)
    {
        try
        {
            await _emails.SendAsync(AccountEmails.EmailChanged(oldEmail), CancellationToken.None);
        }
        catch (EmailUnavailableException ex)
        {
            _logger.LogError(ex, "The old email address of user {UserId} could not be told that it was changed: {Reason}", userId, ex.Message);
        }
    }
}
