namespace MyGameCollection.Core.Domain;

public partial record Game
{
    /// <exception cref="InvalidOperationException">The add-on was changed after somebody saw this version of it.</exception>
    public void EnsureAddOnUnchangedSince(Guid addOnKey, int version) =>
        ItemVersion.EnsureSame(AddOns[IndexOfAddOn(addOnKey)].Version, version);
}
