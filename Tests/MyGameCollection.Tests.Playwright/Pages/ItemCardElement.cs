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

    /// <summary>Checks that the whole card is in view, halfway between the top and the bottom of the screen.</summary>
    public async Task ExpectInTheMiddleAsync()
    {
        await root.WaitForFunctionAsync(
            """
            card => {
                const { top, bottom } = card.getBoundingClientRect();
                return Math.abs((top + bottom) / 2 - window.innerHeight / 2) < 5;
            }
            """);
        await Expect(root).ToBeInViewportAsync(new() { Ratio = 1 });
    }

    /// <summary>Checks that the card starts below a bar at the top of the screen, close to it.</summary>
    public async Task ExpectRightBelowAsync(ILocator bar) =>
        await root.WaitForFunctionAsync(
            """
            (card, bar) => {
                const space = card.getBoundingClientRect().top - bar.getBoundingClientRect().bottom;
                return space >= 0 && space < 30;
            }
            """,
            await bar.ElementHandleAsync());

    private ILocator Button(string name) => root.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = name, Exact = true });
}
