namespace MyGameCollection.Tests.Playwright.Pages;

/// <summary>A part of a page with fields, which are found by their label.</summary>
public class FormElement(ILocator root)
{
    public ILocator Root => root;

    public ILocator Field(string label) => root.GetByLabel(label, new LocatorGetByLabelOptions { Exact = true });

    /// <summary>One of the options next to each other, of which one can be chosen, e.g. "Digital"; also a checkbox.</summary>
    public ILocator Option(string name) => root.GetByRole(AriaRole.Checkbox, new LocatorGetByRoleOptions { Name = name, Exact = true });

    public ILocator Button(string name) => root.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = name, Exact = true });

    /// <summary>Types in a field, and leaves it.</summary>
    public async Task FillAsync(string label, string value)
    {
        await Field(label).FillAsync(value);

        // A list with suggestions stays open otherwise, and a click somewhere else doesn't always close it in time.
        if (await Field(label).GetAttributeAsync("role") == "combobox")
        {
            await Field(label).PressAsync("Escape");
            await Expect(ListOptions).ToHaveCountAsync(0);
        }

        await Field(label).BlurAsync();
    }

    /// <summary>Picks something from a dropdown list.</summary>
    public async Task ChooseAsync(string label, string option)
    {
        await Field(label).ClickAsync();
        await ListOption(option).ClickAsync();
        await Expect(ListOptions).ToHaveCountAsync(0);

        // MudBlazor shows the choice in an input, or as text when the list doesn't tell it how to write one.
        if (await Field(label).EvaluateAsync<bool>("field => field instanceof HTMLInputElement"))
            await Expect(Field(label)).ToHaveValueAsync(option);
        else
            await Expect(Field(label)).ToHaveTextAsync(option);
    }

    /// <summary>Ticks or unticks options of a dropdown list of which several can be chosen, and closes the list.</summary>
    public async Task ToggleOptionsAsync(string label, params string[] options)
    {
        await Field(label).ClickAsync();
        foreach (var option in options)
            await ListOption(option).ClickAsync();

        await root.Page.Keyboard.PressAsync("Escape");
        await Expect(ListOptions).ToHaveCountAsync(0);
    }

    /// <summary>All options of the dropdown list that is open.</summary>
    public ILocator ListOptions => root.Page.GetByRole(AriaRole.Option);

    /// <summary>One of the options of the dropdown list that is open.</summary>
    public ILocator ListOption(string name) => ListOptions.Filter(new LocatorFilterOptions
    {
        Has = root.Page.GetByText(name, new PageGetByTextOptions { Exact = true })
    });

    /// <summary>Adds a name to a field that keeps several, e.g. the developers of a game.</summary>
    public async Task AddNameAsync(string label, string name)
    {
        await Field(label).FillAsync(name);
        await Field(label).PressAsync("Enter");
        await Expect(Names(label).GetByText(name, new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    /// <summary>Removes one of the names below a field that keeps several.</summary>
    public Task RemoveNameAsync(string label, string name) => Names(label)
        .Filter(new LocatorFilterOptions { HasText = name })
        .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Close", Exact = true })
        .ClickAsync();

    /// <summary>The names below a field that keeps several, e.g. the developers of a game.</summary>
    public ILocator Names(string label) => root.Locator(".name-list-field").Filter(HasField(label)).Locator(".mud-chip");

    /// <summary>Empties a dropdown list or date with the cross inside the field.</summary>
    public async Task ClearAsync(string label)
    {
        await root.Locator(".mud-input").Filter(HasField(label))
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Clear", Exact = true })
            .ClickAsync();
        await Expect(Field(label)).ToHaveValueAsync("");
    }

    /// <summary>Picks a day of the month that the calendar opens with: this one, when no date was picked yet.</summary>
    public async Task PickDayAsync(string label, int day)
    {
        await Field(label).ClickAsync();
        await root.Page.Locator(".mud-picker-calendar-day:not(.mud-hidden)")
            .GetByText(day.ToString(), new LocatorGetByTextOptions { Exact = true }).ClickAsync();
    }

    private LocatorFilterOptions HasField(string label) =>
        new() { Has = root.Page.GetByLabel(label, new PageGetByLabelOptions { Exact = true }) };
}
