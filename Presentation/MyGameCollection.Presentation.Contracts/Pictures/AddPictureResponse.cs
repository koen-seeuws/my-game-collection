namespace MyGameCollection.Presentation.Contracts.Pictures;

/// <summary>The new picture.</summary>
public record AddPictureResponse
{
    public required Guid Key { get; init; }
}
