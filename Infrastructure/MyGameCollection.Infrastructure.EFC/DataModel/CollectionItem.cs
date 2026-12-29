using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>The columns games, consoles and accessories have in common: they belong to a collection directly.</summary>
public abstract class CollectionItem : ItemRow
{
    public Region Region { get; set; }

    /// <summary>In UTC. Empty for what was added before this column was there; the ids tell in which order that was.</summary>
    public DateTime? AddedAt { get; set; }

    public int GameCollectionId { get; set; }
    public GameCollection GameCollection { get; set; } = null!;
}
