using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Infrastructure.EFC.DataModel;

/// <summary>Somebody a collection is shared with.</summary>
public class CollectionMember
{
    public int Id { get; set; }

    /// <summary>The id of their account (once per collection).</summary>
    public required string UserId { get; set; }

    public CollectionRole Role { get; set; }

    public int GameCollectionId { get; set; }
    public GameCollection GameCollection { get; set; } = null!;
}
