using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class GameFormRulesTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Theory]
    [InlineData("Price paid", "1000001", "The field Price paid must be between 0 and 1000000")]
    [InlineData("Release year", "1949", "The field Release year must be between 1950 and 2100")]
    [InlineData("Release year", "2101", "The field Release year must be between 1950 and 2100")]
    [InlineData("Day", "32", "The field Day must be between 1 and 31")]
    public async Task Save_WithANumberOutOfRange_SaysWhatIsAllowed(string field, string value, string problem)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.FillAsync("Notes", "Not saved.");
        await form.ChooseAsync("Month", "January");
        await form.FillAsync(field, value);
        await form.Button("Save").ClickAsync();

        await Expect(form.Root.GetByText(problem)).ToBeVisibleAsync();
        (await user.GetGameAsync("Celeste")).Notes.Should().BeNull();
    }

    [Fact]
    public async Task ReleaseDate_DayWithoutAMonth_CantBeFilledIn()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");
        await form.FillAsync("Release year", "2018");
        await Expect(form.Field("Day")).ToBeDisabledAsync();

        await form.ChooseAsync("Month", "January");

        await Expect(form.Field("Day")).ToBeEnabledAsync();
    }

    [Fact]
    public async Task ReleaseDate_MonthWithoutAYear_AsksForTheYear()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.ChooseAsync("Month", "January");
        await form.Button("Save").ClickAsync();

        await Expect(form.Root.GetByText("Enter the release year as well.")).ToBeVisibleAsync();

        await form.FillAsync("Release year", "2018");
        await form.SaveAsync();
        (await user.GetGameAsync("Celeste")).ReleaseDate.Should().Be(new ReleaseDateDto(2018, 1));
    }

    [Fact]
    public async Task ReleaseDate_ThatDoesNotExist_IsRefusedUntilItDoes()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.FillAsync("Release year", "2018");
        await form.ChooseAsync("Month", "February");
        await form.FillAsync("Day", "29");
        await form.Button("Save").ClickAsync();
        await Expect(form.Root.GetByText("That day does not exist in the release month.")).ToBeVisibleAsync();

        await form.FillAsync("Release year", "2020");
        await form.SaveAsync();

        (await user.GetGameAsync("Celeste")).ReleaseDate.Should().Be(new ReleaseDateDto(2020, 2, 29));
    }

    [Fact]
    public async Task ReleaseDate_OnlyTheYear_IsEnough()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");

        await form.FillAsync("Release year", "2018");
        await form.SaveAsync();

        await Expect(App.Item("Celeste").Subtitle).ToHaveTextAsync("Nintendo Switch · 2018");
        (await user.GetGameAsync("Celeste")).ReleaseDate.Should().Be(new ReleaseDateDto(2018));
    }

    [Fact]
    public async Task ReleaseDate_ClearingTheMonth_ClearsTheDay()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste") with { ReleaseDate = new ReleaseDateDto(2018, 1, 25) });
        await App.OpenAsync("/games");
        var form = await App.OpenEditFormAsync("Celeste");
        await Expect(form.Field("Day")).ToHaveValueAsync("25");

        await form.ClearAsync("Month");

        await Expect(form.Field("Day")).ToHaveValueAsync("");
        await form.SaveAsync();
        (await user.GetGameAsync("Celeste")).ReleaseDate.Should().Be(new ReleaseDateDto(2018));
    }
}
