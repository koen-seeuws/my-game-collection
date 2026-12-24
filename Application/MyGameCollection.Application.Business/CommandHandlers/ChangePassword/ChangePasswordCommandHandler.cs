using MyGameCollection.Application.Abstractions;
using MyGameCollection.Application.Abstractions.Commands.ChangePassword;
using MyGameCollection.Application.Abstractions.Services.Accounts;
using MyGameCollection.Application.Business.Decorators;

namespace MyGameCollection.Application.Business.CommandHandlers.ChangePassword;

[NonTransactional]
public class ChangePasswordCommandHandler : ICommandHandler<ChangePasswordCommand>
{
    private readonly IAccountService _accounts;
    private readonly IUserContext _userContext;

    public ChangePasswordCommandHandler(IAccountService accounts, IUserContext userContext)
    {
        _accounts = accounts;
        _userContext = userContext;
    }

    public async Task HandleAsync(ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var errors = await _accounts.ChangePasswordAsync(_userContext.UserId, command.CurrentPassword, command.NewPassword,
            cancellationToken);
        if (errors.Count > 0)
            throw new CommandValidationException(errors);
    }
}
