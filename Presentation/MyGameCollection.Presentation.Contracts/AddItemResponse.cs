namespace MyGameCollection.Presentation.Contracts;

/// <summary>The new game, console or accessory.</summary>
public record AddItemResponse
{
    public required Guid Key { get; init; }
}
