using System.Collections.Immutable;
using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

public record Game
{
    public required Guid Key { get; init; }

    /// <summary>The game's id in the external catalog (IGDB), to look it up again. Empty when not picked from the catalog.</summary>
    public long? CatalogId { get; init; }

    public required string Title { get; init; }

    /// <summary>The system the game runs on, e.g. "Super Nintendo".</summary>
    public required string Platform { get; init; }

    /// <summary>The edition, e.g. "Game of the Year Edition" or "Pre-Udder Edition". Empty for the standard release.</summary>
    public string? Edition { get; init; }

    /// <summary>The game's genres, e.g. "Platform" or "Role-playing (RPG)". Empty when unknown.</summary>
    public IReadOnlyList<string> Genres { get; init; } = [];

    /// <summary>The studios that made the game, e.g. "Nintendo EPD". Empty when unknown.</summary>
    public IReadOnlyList<string> Developers { get; init; } = [];

    /// <summary>The companies that brought the game out, e.g. "Nintendo". Empty when unknown.</summary>
    public IReadOnlyList<string> Publishers { get; init; } = [];

    /// <summary>The series or franchise the game belongs to, e.g. "Super Mario". Empty when unknown.</summary>
    public string? Series { get; init; }

    /// <summary>A game of its own, a remake, a bundle... Empty when unknown. Add-ons are not games: see <see cref="AddOns"/>.</summary>
    public GameType? Type { get; init; }

    /// <summary>The age rating on the box for the game's region, e.g. "PEGI 7" or "ESRB E10+". Empty when unknown.</summary>
    public string? AgeRating { get; init; }

    /// <summary>Physical copy, bought download or subscription (e.g. PS Plus).</summary>
    public GameFormat Format { get; init; } = GameFormat.Physical;

    /// <summary>Single-player, couch or online multiplayer, and how many can play. Empty when unknown.</summary>
    public PlayerModes? Players { get; init; }

    public Region Region { get; init; } = Region.Pal;
    public ItemCondition Condition { get; init; } = ItemCondition.Good;
    public Completeness Completeness { get; init; } = Completeness.Loose;
    public CollectionStatus Status { get; init; } = CollectionStatus.Owned;
    public ReleaseDate? ReleaseDate { get; init; }
    public DateOnly? PurchaseDate { get; init; }
    public decimal? PurchasePrice { get; init; }

    /// <summary>Bought new or secondhand. Empty when unknown, and for wishlist items and digital games.</summary>
    public PurchaseOrigin? PurchaseOrigin { get; init; }

    /// <summary>How far the owner got with playing the game. Empty when not tracked.</summary>
    public PlayStatus? PlayStatus { get; init; }

    /// <summary>When the game was completed (or 100%'d). Only kept for a completed game; empty when unknown.</summary>
    public DateOnly? CompletedOn { get; init; }

    public string? Notes { get; init; }

    /// <summary>Absolute http(s) URL of a cover art or picture, e.g. IGDB's. Kept when an own picture is the thumbnail.</summary>
    public string? ThumbnailUrl { get; init; }

    /// <summary>The owner's own pictures, one of which can be the thumbnail instead of <see cref="ThumbnailUrl"/>.</summary>
    public ItemPictures Pictures { get; init; } = ItemPictures.None;

    /// <summary>The DLC, expansions... owned or wished for this game.</summary>
    public ImmutableList<AddOn> AddOns { get; init; } = [];
}
