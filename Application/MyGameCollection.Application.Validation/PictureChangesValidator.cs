using FluentValidation;
using MyGameCollection.Application.Abstractions.Commands;

namespace MyGameCollection.Application.Validation;

/// <summary>The rules for changing an item's pictures, part of the validators of the commands that save an item.</summary>
internal sealed class PictureChangesValidator : AbstractValidator<PictureChanges>
{
    public PictureChangesValidator()
    {
        RuleForEach(p => p.Added).Picture();
        RuleFor(p => p.Thumbnail)
            .Must((pictures, thumbnail) => thumbnail?.AddedIndex is not { } index
                || (thumbnail.PictureKey is null && index >= 0 && index < pictures.Added.Count))
            .WithMessage("Choose one of the item's pictures as its thumbnail.");
    }
}
