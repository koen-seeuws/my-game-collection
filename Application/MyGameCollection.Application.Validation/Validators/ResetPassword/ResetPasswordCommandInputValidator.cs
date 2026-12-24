using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.ResetPassword;

namespace MyGameCollection.Application.Validation.Validators.ResetPassword;

public sealed class ResetPasswordCommandInputValidator : CommandInputValidatorBase<ResetPasswordCommand>
{
    public ResetPasswordCommandInputValidator()
    {
        RuleFor(c => c.Password).NotEmpty().WithMessage("Choose a password.");
        RuleFor(c => c.UserId).NotEmpty().WithMessage("This link is invalid.");
        RuleFor(c => c.Token).NotEmpty().WithMessage("This link is invalid.");
    }
}
