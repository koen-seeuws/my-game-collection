using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.UndoEmailChange;

namespace MyGameCollection.Application.Validation.Validators.UndoEmailChange;

public sealed class UndoEmailChangeCommandInputValidator : CommandInputValidatorBase<UndoEmailChangeCommand>
{
    public UndoEmailChangeCommandInputValidator()
    {
        RuleFor(c => c.Password).NotEmpty().WithMessage("Choose a password.");
        RuleFor(c => c.Token).NotEmpty().WithMessage("This link is invalid.");
    }
}
