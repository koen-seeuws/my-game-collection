namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>The add-ons in the details of a game.</summary>
public sealed class GameAddOnsElement(DialogElement gameDetails)
{
    public ILocator Root => gameDetails.Root.Locator(".game-add-ons");

    /// <summary>The titles of all add-ons, in order.</summary>
    public ILocator Titles => Root.Locator(".add-on-title");

    public ILocator AddButton => gameDetails.Button("Add DLC or expansion");

    /// <summary>What is known about an add-on at a glance: its type, its format, and its price or "Wishlist".</summary>
    public ILocator Tags(string addOn) => Root.GetByRole(AriaRole.Listitem).Filter(new LocatorFilterOptions
    {
        Has = Root.Page.Locator(".add-on-title").GetByText(addOn, new LocatorGetByTextOptions { Exact = true })
    }).Locator(".item-tag");

    /// <summary>The add-on itself, which opens its form.</summary>
    public ILocator EditButton(string addOn) => Root.GetByTitle($"Edit {addOn}", new LocatorGetByTitleOptions { Exact = true });

    public ILocator DeleteButton(string addOn) => gameDetails.Button($"Delete {addOn}");

    /// <summary>Moves an add-on from the wishlist to the collection.</summary>
    public ILocator GotButton(string addOn) => gameDetails.Button($"Got {addOn}");
}
