using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.UndoEmailChange;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;
using MyGameCollection.Application.Business.Emails;

namespace MyGameCollection.Application.Business.CommandHandlers.UndoEmailChange;

/// <summary>Runs for someone who can't sign in: the token from the email is the authorization.</summary>
[NonTransactional]
public class UndoEmailChangeCommandHandler : ICommandHandler<UndoEmailChangeCommand, UndoEmailChangeCommandReply>
{
    private readonly IAccountService _accounts;
    private readonly OldAddressNotifier _oldAddress;

    public UndoEmailChangeCommandHandler(IAccountService accounts, OldAddressNotifier oldAddress)
    {
        _accounts = accounts;
        _oldAddress = oldAddress;
    }

    public async Task<UndoEmailChangeCommandReply> HandleAsync(UndoEmailChangeCommand command, CancellationToken cancellationToken)
    {
        var result = await _accounts.UndoEmailChangeAsync(command.Token, command.Password, cancellationToken);
        if (result.Before is { } before)
            await _oldAddress.NotifyAsync(before, result.UndoToken);

        return new UndoEmailChangeCommandReply { Errors = result.Errors };
    }
}
