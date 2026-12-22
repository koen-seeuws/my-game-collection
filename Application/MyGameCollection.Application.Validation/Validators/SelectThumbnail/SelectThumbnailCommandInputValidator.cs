using MyGameCollection.Application.Abstractions.Commands.SelectThumbnail;

namespace MyGameCollection.Application.Validation.Validators.SelectThumbnail;

public sealed class SelectThumbnailCommandInputValidator : CommandInputValidatorBase<SelectThumbnailCommand>
{
    public SelectThumbnailCommandInputValidator()
    {
        RuleFor(c => c.ItemType).ItemType();
        RuleFor(c => c.ItemKey).ItemKey();
    }
}
