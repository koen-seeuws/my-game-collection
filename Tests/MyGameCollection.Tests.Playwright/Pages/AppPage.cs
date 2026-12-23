namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>What a user sees on any page of the app: the menu, the items of a collection, messages and dialogs.</summary>
public sealed class AppPage(IPage page)
{
    /// <summary>The name of the page that is open.</summary>
    public ILocator Heading => page.Locator("h4");

    public ILocator Menu => page.GetByRole(AriaRole.Navigation);

    /// <summary>The search field, filters and buttons above the items of a collection.</summary>
    public FormElement Toolbar => new(page.Locator(".item-toolbar"));

    public ILocator SearchField => Toolbar.Root.GetByPlaceholder("Search");

    /// <summary>The titles of all items on the page, in order.</summary>
    public ILocator ItemTitles => page.Locator(".item-card-title");

    /// <summary>The names of the platforms the games are grouped by, or the kinds of items on the wishlist.</summary>
    public ILocator GroupTitles => page.Locator(".item-group-title");

    /// <summary>Opens a page, e.g. "/games", and waits until the app has started.</summary>
    public async Task OpenAsync(string path)
    {
        await page.GotoAsync(path);
        await Expect(Heading).ToBeVisibleAsync();
    }

    public ILocator Button(string name) => page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = name, Exact = true });

    public ItemCardElement Item(string title) => new(page.Locator(".item-card").Filter(new LocatorFilterOptions
    {
        Has = page.Locator(".item-card-title").GetByText(title, new LocatorGetByTextOptions { Exact = true })
    }));

    /// <summary>The dialog with this title, e.g. "Add game".</summary>
    public DialogElement Dialog(string title) =>
        new(page.GetByRole(AriaRole.Dialog, new PageGetByRoleOptions { Name = title, Exact = true }));

    /// <summary>Opens the details of an item.</summary>
    public async Task<DialogElement> OpenDetailsAsync(string itemTitle, string dialogTitle)
    {
        await Item(itemTitle).OpenButton.ClickAsync();
        return Dialog(dialogTitle);
    }

    /// <summary>Checks that a message pops up in the corner, e.g. "'Zelda' added.".</summary>
    public Task ExpectMessageAsync(string text) =>
        Expect(page.Locator(".mud-snackbar").Filter(new LocatorFilterOptions { HasText = text })).ToBeVisibleAsync();
}
