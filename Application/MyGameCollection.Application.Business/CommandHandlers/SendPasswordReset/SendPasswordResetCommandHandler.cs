using Microsoft.Extensions.Logging;
using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.SendPasswordReset;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Abstractions.Services.Emails;
using MyGameCollection.Application.Business.Decorators;
using MyGameCollection.Application.Business.Emails;

namespace MyGameCollection.Application.Business.CommandHandlers.SendPasswordReset;

/// <summary>Runs for someone who can't sign in, so nothing it finds out about the account may reach them.</summary>
[NonTransactional]
public class SendPasswordResetCommandHandler : ICommandHandler<SendPasswordResetCommand>
{
    private readonly IAccountService _accounts;
    private readonly IAccountLinks _links;
    private readonly IEmailService _emails;
    private readonly ILogger<SendPasswordResetCommandHandler> _logger;

    public SendPasswordResetCommandHandler(IAccountService accounts, IAccountLinks links, IEmailService emails,
        ILogger<SendPasswordResetCommandHandler> logger)
    {
        _accounts = accounts;
        _links = links;
        _emails = emails;
        _logger = logger;
    }

    public async Task HandleAsync(SendPasswordResetCommand command, CancellationToken cancellationToken)
    {
        var reset = await _accounts.CreatePasswordResetAsync(command.Email.Trim(), SendPasswordResetCommand.Interval, cancellationToken);
        if (reset is null)
            return;

        var userId = reset.Account.UserId;
        await _emails.SendAsync(
            AccountEmails.PasswordReset(reset.Account, _links.ToResetPassword(userId, reset.Token), SendPasswordResetCommand.ValidFor),
            cancellationToken);

        // Only now: after a failure, they can try again right away.
        await _accounts.MarkPasswordResetSentAsync(userId, cancellationToken);
        _logger.LogInformation("User {UserId} was emailed a link to choose a new password.", userId);
    }
}
