using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Application.Abstractions.Commands.AddAccessory;

public record AddAccessoryCommand : ICommandInterfaces<AddAccessoryCommandReply>
{
    /// <summary>The collection to add it to: one that is shared with the user as an editor. Empty for their own.</summary>
    public string? CollectionKey { get; init; }

    public required string Name { get; init; }
    public AccessoryType Type { get; init; }

    /// <summary>The system it is for; empty when it works with anything.</summary>
    public string? Platform { get; init; }
    public string? Manufacturer { get; init; }
    public string? Model { get; init; }

    /// <summary>Colour or special edition, e.g. "Ocean Blue".</summary>
    public string? Colour { get; init; }

    /// <summary>How many of this exact accessory there are.</summary>
    public int Quantity { get; init; } = 1;
    public Region Region { get; init; }
    public ItemCondition Condition { get; init; }
    public Completeness Completeness { get; init; }
    public CollectionStatus Status { get; init; }
    public DateOnly? PurchaseDate { get; init; }

    /// <summary>What was paid for all of them together.</summary>
    public decimal? PurchasePrice { get; init; }

    /// <summary>Bought new or secondhand; empty when unknown.</summary>
    public PurchaseOrigin? PurchaseOrigin { get; init; }
    public string? Notes { get; init; }

    /// <summary>Absolute http(s) URL of a picture shown on the item's card.</summary>
    public string? ThumbnailUrl { get; init; }

    /// <summary>
    /// The owner's own pictures of the item, in the order they are added: JPEG, PNG or WebP images of at most
    /// <see cref="CollectionItemLimits.MaxPictureBytes"/> each.
    /// </summary>
    public IReadOnlyList<byte[]> Pictures { get; init; } = [];

    /// <summary>
    /// The position in <see cref="Pictures"/>, counted from 0, of the one that represents the item. Empty when that is the
    /// one at <see cref="ThumbnailUrl"/>.
    /// </summary>
    public int? ThumbnailPictureIndex { get; init; }
}

/// <summary>The new accessory.</summary>
public record AddAccessoryCommandReply
{
    public required Guid Key { get; init; }
}
