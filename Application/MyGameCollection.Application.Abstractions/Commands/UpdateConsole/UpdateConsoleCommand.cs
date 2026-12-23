using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Commands.UpdateConsole;

public record UpdateConsoleCommand : ICommand
{
    public required Guid Key { get; init; }

    /// <summary>The version that was changed: when it has another one by now, somebody else changed it too, and nothing is saved.</summary>
    public required int Version { get; init; }

    public required string Name { get; init; }
    public required string Manufacturer { get; init; }
    public string? Model { get; init; }

    /// <summary>Colour or special edition, e.g. "Tribal Edition".</summary>
    public string? Colour { get; init; }
    public Region Region { get; init; }
    public ItemCondition Condition { get; init; }
    public Completeness Completeness { get; init; }
    public CollectionStatus Status { get; init; }
    public ReleaseDate? ReleaseDate { get; init; }
    public DateOnly? PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }

    /// <summary>Bought new or secondhand; empty when unknown.</summary>
    public PurchaseOrigin? PurchaseOrigin { get; init; }
    public string? Notes { get; init; }

    /// <summary>Absolute http(s) URL of a cover art or picture shown on the item's card.</summary>
    public string? ThumbnailUrl { get; init; }

    /// <summary>The item's id in the external catalog (IGDB). Empty when not picked from the catalog.</summary>
    public long? CatalogId { get; init; }

    /// <summary>What changes about the owner's own pictures of the item.</summary>
    public PictureChanges Pictures { get; init; } = PictureChanges.None;
}
