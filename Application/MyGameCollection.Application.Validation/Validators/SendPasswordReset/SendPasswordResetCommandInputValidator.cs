using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.SendPasswordReset;

namespace MyGameCollection.Application.Validation.Validators.SendPasswordReset;

public sealed class SendPasswordResetCommandInputValidator : CommandInputValidatorBase<SendPasswordResetCommand>
{
    public SendPasswordResetCommandInputValidator()
    {
        RuleFor(c => c.Email).NotEmpty().WithMessage("Enter your email address.");
    }
}
