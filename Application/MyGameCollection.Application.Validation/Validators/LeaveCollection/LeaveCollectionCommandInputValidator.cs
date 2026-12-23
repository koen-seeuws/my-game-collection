using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands.LeaveCollection;

namespace MyGameCollection.Application.Validation.Validators.LeaveCollection;

public sealed class LeaveCollectionCommandInputValidator : CommandInputValidatorBase<LeaveCollectionCommand>
{
    public LeaveCollectionCommandInputValidator()
    {
        RuleFor(c => c.CollectionKey).NotEmpty();
    }
}
