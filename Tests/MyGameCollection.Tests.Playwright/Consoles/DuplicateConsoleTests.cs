using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Consoles;

public sealed class DuplicateConsoleTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Duplicate_KeepsEverything()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Console("PlayStation 2", "Sony Computer Entertainment") with
        {
            Model = "SCPH-77004",
            Colour = "Satin Silver",
            Region = Region.NtscJ,
            Condition = ItemCondition.VeryGood,
            Completeness = Completeness.Boxed,
            ReleaseDate = new ReleaseDateDto(2004, 10, 29),
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 79.5m,
            PurchaseOrigin = PurchaseOrigin.Secondhand,
            Notes = "The tray sticks.",
            ThumbnailUrl = "https://images.igdb.com/igdb/image/upload/t_logo_med/ps2.png",
            CatalogId = 8
        });
        var original = await user.GetConsoleAsync("PlayStation 2");
        await App.OpenAsync("/consoles");

        var form = await App.OpenDuplicateFormAsync("PlayStation 2", "console");
        await Expect(form.Field("System")).ToHaveValueAsync("PlayStation 2");
        await form.FillAsync("System", "PlayStation 2 Slim");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'PlayStation 2 Slim' added.");
        await Expect(App.ItemTitles).ToHaveCountAsync(2);
        (await user.GetConsoleAsync("PlayStation 2 Slim")).Should()
            .BeEquivalentTo(original, options => options.Excluding(c => c.Key).Excluding(c => c.Name)
                // Its own, once items know when they were added.
                .Excluding(member => member.Path == "AddedAt"));
        (await user.GetConsoleAsync("PlayStation 2")).Should().BeEquivalentTo(original);
    }
}
