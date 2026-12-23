namespace MyGameCollection.Core.Domain;

/// <summary>
/// Keeps somebody from overwriting what somebody else changed since they opened the form. Only what is in the form counts:
/// changing the pictures or an add-on of a game doesn't give the game itself another version.
/// </summary>
internal static class ItemVersion
{
    public static void EnsureSame(int current, int seen)
    {
        if (current != seen)
            throw new InvalidOperationException("It was changed in the meantime. Close the form and open it again to see what changed.");
    }
}
