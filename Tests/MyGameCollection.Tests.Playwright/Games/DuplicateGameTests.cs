using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.Games;

public sealed class DuplicateGameTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Duplicate_KeepsEverythingButTheAddOns()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Hades", "PlayStation 5") with
        {
            Edition = "Limited Edition",
            Genres = ["Adventure", "Indie"],
            Developers = ["Supergiant Games"],
            Publishers = ["Private Division"],
            Series = "Greek myths",
            Type = GameType.Port,
            AgeRating = "PEGI 12",
            Players = new PlayerModesDto { SinglePlayer = true, Multiplayer = true, MaxLocalPlayers = 2, MaxOnlinePlayers = 4, CouchCoop = true },
            Region = Region.NtscU,
            Condition = ItemCondition.NearMint,
            Completeness = Completeness.Boxed,
            ReleaseDate = new ReleaseDateDto(2021, 8, 13),
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 24.99m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            PlayStatus = PlayStatus.Completed,
            CompletedOn = new DateOnly(2024, 4, 9),
            Notes = "A gift.",
            ThumbnailUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/hades.jpg",
            CatalogId = 113112
        });
        await user.AddAsync("Hades", Items.AddOn("Soundtrack"));
        var original = await user.GetGameAsync("Hades");
        await App.OpenAsync("/games");

        var form = await App.OpenDuplicateFormAsync("Hades", "game");
        await Expect(form.Field("Title")).ToHaveValueAsync("Hades");
        await form.FillAsync("Title", "Hades for Luigi");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Hades for Luigi' added.");
        await App.ExpectGamesAsync("Hades", "Hades for Luigi");
        var copy = await user.GetGameAsync("Hades for Luigi");
        copy.Should().BeEquivalentTo(original, options => options.Excluding(g => g.Key).Excluding(g => g.Title).Excluding(g => g.AddOns)
            // Its own, once items know when they were added.
            .Excluding(member => member.Path == "AddedAt"));
        copy.AddOns.Should().BeEmpty();
        (await user.GetGameAsync("Hades")).Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task Duplicate_SavedAsItIs_AddsTheSameGameAgain()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        var form = await App.OpenDuplicateFormAsync("Celeste", "game");
        await form.SaveAsync();

        await App.ExpectGamesAsync("Celeste", "Celeste");
        (await user.GetGamesAsync()).Select(g => g.Key).Should().OnlyHaveUniqueItems().And.HaveCount(2);
    }

    [Fact]
    public async Task Duplicate_Cancelled_AddsNothing()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        var original = await user.GetGameAsync("Celeste");
        await App.OpenAsync("/games");

        var form = await App.OpenDuplicateFormAsync("Celeste", "game");
        await form.FillAsync("Title", "Hades");
        await form.ConfirmAsync("Cancel");

        // The details open with what is stored, not with what was typed in the form of the copy.
        await Expect((await App.OpenDetailsAsync("Celeste")).Detail("Platform")).ToHaveTextAsync("Nintendo Switch");
        await App.ExpectGamesAsync("Celeste");
        (await user.GetGamesAsync()).Should().ContainSingle().Which.Should().BeEquivalentTo(original);
    }

    [Fact]
    public async Task Duplicate_IsNotOfferedInAForm()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        await App.OpenAsync("/games");

        var form = await App.OpenEditFormAsync("Celeste");
        await Expect(form.Button("Save")).ToBeVisibleAsync();
        await Expect(form.Button("Duplicate")).ToHaveCountAsync(0);
        await form.ConfirmAsync("Cancel");

        form = await App.OpenDuplicateFormAsync("Celeste", "game");
        await Expect(form.Button("Save")).ToBeVisibleAsync();
        await Expect(form.Button("Duplicate")).ToHaveCountAsync(0);
    }
}
