using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ChangeName;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.ChangeName;

[NonTransactional]
public class ChangeNameCommandHandler : ICommandHandler<ChangeNameCommand>
{
    private readonly IAccountService _accounts;
    private readonly IUserContext _userContext;

    public ChangeNameCommandHandler(IAccountService accounts, IUserContext userContext)
    {
        _accounts = accounts;
        _userContext = userContext;
    }

    public Task HandleAsync(ChangeNameCommand command, CancellationToken cancellationToken) =>
        _accounts.ChangeNameAsync(_userContext.UserId, command.FirstName.Trim(), command.LastName.Trim(), cancellationToken);
}
