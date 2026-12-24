using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ConfirmEmail;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.ConfirmEmail;

/// <summary>Runs for someone who has no account yet: the token from the email is the authorization.</summary>
[NonTransactional]
public class ConfirmEmailCommandHandler : ICommandHandler<ConfirmEmailCommand, ConfirmEmailCommandReply>
{
    private readonly IAccountService _accounts;

    public ConfirmEmailCommandHandler(IAccountService accounts)
    {
        _accounts = accounts;
    }

    public async Task<ConfirmEmailCommandReply> HandleAsync(ConfirmEmailCommand command, CancellationToken cancellationToken) =>
        new() { Errors = await _accounts.ConfirmEmailAsync(command.Token, cancellationToken) };
}
