namespace MyGameCollection.Core.Domain;

public static partial class CollectionItemOperations
{
    /// <exception cref="InvalidOperationException">The item was changed after somebody saw this version of it.</exception>
    public static void EnsureUnchangedSince(this CollectionItem item, int version) => ItemVersion.EnsureSame(item.Version, version);
}
