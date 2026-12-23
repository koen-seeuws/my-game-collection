using MyGameCollection.Core.Domain.Abstractions;

namespace MyGameCollection.Core.Domain;

/// <summary>Somebody a collection is shared with.</summary>
public record CollectionMember
{
    /// <summary>The id of their account.</summary>
    public required string UserId { get; init; }

    /// <summary>Never <see cref="CollectionRole.Owner"/>.</summary>
    public required CollectionRole Role { get; init; }
}
