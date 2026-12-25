using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.ChangePassword;

namespace MyGameCollection.Application.Validation.Validators.ChangePassword;

public sealed class ChangePasswordCommandInputValidator : CommandInputValidatorBase<ChangePasswordCommand>
{
    public ChangePasswordCommandInputValidator()
    {
        RuleFor(c => c.CurrentPassword).NotEmpty().WithMessage("Enter your current password.");
        RuleFor(c => c.NewPassword).NotEmpty().WithMessage("Choose a password.");
    }
}
