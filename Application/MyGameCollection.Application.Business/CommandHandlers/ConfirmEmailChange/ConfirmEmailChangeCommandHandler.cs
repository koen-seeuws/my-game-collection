using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ConfirmEmailChange;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;
using MyGameCollection.Application.Business.Emails;

namespace MyGameCollection.Application.Business.CommandHandlers.ConfirmEmailChange;

[NonTransactional]
public class ConfirmEmailChangeCommandHandler : ICommandHandler<ConfirmEmailChangeCommand, ConfirmEmailChangeCommandReply>
{
    private readonly IAccountService _accounts;
    private readonly OldAddressNotifier _oldAddress;
    private readonly IUserContext _userContext;

    public ConfirmEmailChangeCommandHandler(IAccountService accounts, OldAddressNotifier oldAddress, IUserContext userContext)
    {
        _accounts = accounts;
        _oldAddress = oldAddress;
        _userContext = userContext;
    }

    public async Task<ConfirmEmailChangeCommandReply> HandleAsync(ConfirmEmailChangeCommand command, CancellationToken cancellationToken)
    {
        var result = await _accounts.ConfirmEmailChangeAsync(_userContext.UserId, command.Token, cancellationToken);
        if (result.Before is { } before)
            await _oldAddress.NotifyAsync(before, result.UndoToken);

        return new ConfirmEmailChangeCommandReply { Errors = result.Errors };
    }
}
