using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Tests.Playwright.Infrastructure;

namespace MyGameCollection.Tests.Playwright.Accessories;

public sealed class DuplicateAccessoryTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    [Fact]
    public async Task Duplicate_KeepsEverything()
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Accessory("Memory Card", AccessoryType.Storage) with
        {
            Platform = "PlayStation 2",
            Manufacturer = "Mad Catz",
            Model = "SCPH-10020",
            Colour = "Ocean Blue",
            Quantity = 3,
            Region = Region.RegionFree,
            Condition = ItemCondition.Mint,
            Completeness = Completeness.Sealed,
            PurchaseDate = new DateOnly(2024, 3, 9),
            PurchasePrice = 19.75m,
            PurchaseOrigin = PurchaseOrigin.New,
            Notes = "One for each game.",
            ThumbnailUrl = "https://images.igdb.com/igdb/image/upload/t_cover_big/card.jpg"
        });
        var original = await user.GetAccessoryAsync("Memory Card");
        await App.OpenAsync("/accessories");

        var form = await App.OpenDuplicateFormAsync("Memory Card", "accessory");
        await Expect(form.Field("Name")).ToHaveValueAsync("Memory Card");
        await form.FillAsync("Name", "Memory Card (8 MB)");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Memory Card (8 MB)' added.");
        await Expect(App.ItemTitles).ToHaveCountAsync(2);
        (await user.GetAccessoryAsync("Memory Card (8 MB)")).Should()
            .BeEquivalentTo(original, options => options.Excluding(a => a.Key).Excluding(a => a.Name)
                // Its own, once items know when they were added.
                .Excluding(member => member.Path == "AddedAt"));
        (await user.GetAccessoryAsync("Memory Card")).Should().BeEquivalentTo(original);
    }
}
