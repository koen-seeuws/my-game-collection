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
        await Field(label).BlurAsync();
    }

    /// <summary>Picks something from a dropdown list.</summary>
    public async Task ChooseAsync(string label, string option)
    {
        await Field(label).ClickAsync();
        await ListOption(option).ClickAsync();
        await Expect(Field(label)).ToHaveValueAsync(option);
    }

    /// <summary>One of the options of the dropdown list that is open.</summary>
    public ILocator ListOption(string name) => root.Page.GetByRole(AriaRole.Option).Filter(new LocatorFilterOptions
    {
        Has = root.Page.GetByText(name, new PageGetByTextOptions { Exact = true })
    });

    /// <summary>Adds a name to a field that keeps several, e.g. the developers of a game.</summary>
    public async Task AddNameAsync(string label, string name)
    {
        await Field(label).FillAsync(name);
        await Field(label).PressAsync("Enter");
        await Expect(root.Locator(".name-list-field .mud-chip").GetByText(name, new LocatorGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    /// <summary>Picks a day of the month that the calendar opens with: this one, when no date was picked yet.</summary>
    public async Task PickDayAsync(string label, int day)
    {
        await Field(label).ClickAsync();
        await root.Page.Locator(".mud-picker-calendar-day:not(.mud-hidden)")
            .GetByText(day.ToString(), new LocatorGetByTextOptions { Exact = true }).ClickAsync();
    }
}
