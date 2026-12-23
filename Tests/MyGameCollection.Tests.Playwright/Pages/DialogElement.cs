namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>A dialog: the details or the form of an item, or a question.</summary>
public sealed class DialogElement(ILocator root) : FormElement(root)
{
    /// <summary>Whether the item in the details is owned or on the wishlist.</summary>
    public ILocator Status => Root.Locator(".status-chip");

    /// <summary>The value next to a label in the read-only details of an item.</summary>
    public ILocator Detail(string label) => Root.Locator(".detail-field").Filter(new LocatorFilterOptions
    {
        Has = Root.Page.Locator(".detail-label").GetByText(label, new LocatorGetByTextOptions { Exact = true })
    }).Locator(".detail-value");

    /// <summary>Goes from the details to the form.</summary>
    public Task EditAsync() => Button("Edit").ClickAsync();

    /// <summary>Saves the form, and waits until the dialog closed.</summary>
    public Task SaveAsync() => ConfirmAsync("Save");

    /// <summary>Answers a question, e.g. with "Delete", and waits until the dialog closed.</summary>
    public async Task ConfirmAsync(string button)
    {
        await Button(button).ClickAsync();
        await Expect(Root).ToBeHiddenAsync();
    }

    /// <summary>Searches on IGDB, and picks one of the games or consoles found.</summary>
    public async Task PickFromCatalogAsync(string name)
    {
        await SearchCatalogAsync(name);
        await CatalogResults.GetByText(name).First.ClickAsync();
        await Expect(Root.GetByText($"Filled in from '{name}'.")).ToBeVisibleAsync();
    }

    public async Task SearchCatalogAsync(string text)
    {
        await Root.Locator(".catalog-lookup-field input").FillAsync(text);
        await Button("Search").ClickAsync();
    }

    public ILocator CatalogResults => Root.Locator(".catalog-results .mud-list-item");
}
