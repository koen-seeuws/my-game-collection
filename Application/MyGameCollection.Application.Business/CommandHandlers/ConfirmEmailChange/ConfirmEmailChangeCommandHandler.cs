using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ConfirmEmailChange;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.ConfirmEmailChange;

[NonTransactional]
public class ConfirmEmailChangeCommandHandler : ICommandHandler<ConfirmEmailChangeCommand, ConfirmEmailChangeCommandReply>
{
    private readonly IAccountService _accounts;
    private readonly IUserContext _userContext;

    public ConfirmEmailChangeCommandHandler(IAccountService accounts, IUserContext userContext)
    {
        _accounts = accounts;
        _userContext = userContext;
    }

    public async Task<ConfirmEmailChangeCommandReply> HandleAsync(ConfirmEmailChangeCommand command, CancellationToken cancellationToken) =>
        new() { Errors = await _accounts.ConfirmEmailChangeAsync(_userContext.UserId, command.Token, cancellationToken) };
}
