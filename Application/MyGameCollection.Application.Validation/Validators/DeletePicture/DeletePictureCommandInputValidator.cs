using MyGameCollection.Application.Abstractions.Commands.DeletePicture;

namespace MyGameCollection.Application.Validation.Validators.DeletePicture;

public sealed class DeletePictureCommandInputValidator : CommandInputValidatorBase<DeletePictureCommand>
{
    public DeletePictureCommandInputValidator()
    {
        RuleFor(c => c.ItemType).ItemType();
        RuleFor(c => c.ItemKey).ItemKey();
        RuleFor(c => c.PictureKey).PictureKey();
    }
}
