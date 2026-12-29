namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>The card of a game, add-on, console or accessory.</summary>
public sealed class ItemCardElement(ILocator root)
{
    public ILocator Root => root;

    /// <summary>Everything the card offers to do.</summary>
    public ILocator Buttons => root.GetByRole(AriaRole.Button);

    /// <summary>What is below the title, e.g. a game's platform.</summary>
    public ILocator Subtitle => root.Locator(".item-card-subtitle");

    public ILocator Price => root.Locator(".item-card-price");

    /// <summary>Small labels, e.g. the region or the play status.</summary>
    public ILocator Tags => root.Locator(".item-tag");

    public ILocator WishlistBadge => root.Locator(".item-card-badge").GetByText("Wishlist");

    /// <summary>The number on the picture: how many games there are for a console, or how many there are of an accessory.</summary>
    public ILocator Count => root.Locator(".item-card-badge.end");

    public ILocator NotesIcon => root.Locator(".item-card-notes");

    /// <summary>Only when there is a picture; otherwise an icon is shown.</summary>
    public ILocator Picture => root.Locator(".item-card-media img");

    public ILocator OpenButton => Button("Open");

    /// <summary>Moves an item from the wishlist to the collection.</summary>
    public ILocator GotItButton => Button("Got it");

    private ILocator Button(string name) => root.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = name, Exact = true });
}
