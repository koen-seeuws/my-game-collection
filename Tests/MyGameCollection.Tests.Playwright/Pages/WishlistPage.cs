namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>What only the wishlist page has; its cards are those of <see cref="AppPage"/>.</summary>
public sealed class WishlistPage(IPage page)
{
    /// <summary>The heading of a kind of items, with how many there are, e.g. "Games" and 2.</summary>
    public ILocator Group(string kind, int count) => HeadingNamed($"{kind} {count}", exact: true);

    /// <summary>The heading above the add-ons, whatever their number.</summary>
    public ILocator AddOnsGroup => HeadingNamed("DLC and expansions", exact: false);

    private ILocator HeadingNamed(string name, bool exact) =>
        page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = name, Exact = exact });
}
