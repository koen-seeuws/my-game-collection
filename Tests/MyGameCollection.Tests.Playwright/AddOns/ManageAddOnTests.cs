using MyGameCollection.Presentation.Contracts;
using MyGameCollection.Presentation.Contracts.AddOns;
using MyGameCollection.Tests.Playwright.Infrastructure;
using MyGameCollection.Tests.Playwright.Pages;

namespace MyGameCollection.Tests.Playwright.AddOns;

public sealed class ManageAddOnTests(TestEnvironment environment) : PlaywrightTest(environment)
{
    private static readonly AddAddOnRequest WishedAddOn = Items.AddOn("Farewell") with { Status = CollectionStatus.Wishlist };

    private GameAddOnsElement AddOns => new(App.Dialog("Celeste"));

    [Fact]
    public async Task AddOns_ShowTheirTypeFormatAndPrice()
    {
        await OpenGameWithAsync(
            Items.AddOn("Farewell", AddOnType.Expansion) with { Format = GameFormat.Physical, PurchasePrice = 14.5m },
            Items.AddOn("Soundtrack", AddOnType.Other));

        await Expect(AddOns.Tags("Farewell")).ToContainTextAsync(["Expansion", "Physical", "14,50"]);
        await Expect(AddOns.Tags("Soundtrack")).ToHaveTextAsync(["Other", "Digital"]);
    }

    [Fact]
    public async Task EditAddOn_ChangesIt()
    {
        await OpenGameWithAsync(Items.AddOn("Farewel"));

        await AddOns.EditButton("Farewel").ClickAsync();
        var form = App.Dialog("Farewel");
        await form.FillAsync("Title", "Farewell");
        await form.ChooseAsync("Type", "Season pass");
        await form.SaveAsync();

        await App.ExpectMessageAsync("'Farewell' updated.");
        await Expect(AddOns.Titles).ToHaveTextAsync(["Farewell"]);
        await Expect(AddOns.Tags("Farewell")).ToHaveTextAsync(["Season pass", "Digital"]);
    }

    [Fact]
    public async Task EditAddOn_ToTheWishlist_ShowsThatInsteadOfItsPrice()
    {
        await OpenGameWithAsync(Items.AddOn("Farewell") with { PurchasePrice = 4.99m });
        await Expect(AddOns.Tags("Farewell")).ToContainTextAsync(["DLC", "Digital", "4,99"]);

        await AddOns.EditButton("Farewell").ClickAsync();
        var form = App.Dialog("Farewell");
        await form.ChooseAsync("Status", "Wishlist");
        await Expect(form.Field("Price paid")).ToBeHiddenAsync();
        await form.SaveAsync();

        await Expect(AddOns.Tags("Farewell")).ToHaveTextAsync(["DLC", "Digital", "Wishlist"]);
    }

    [Fact]
    public async Task GotAddOn_MovesItToTheCollection()
    {
        await OpenGameWithAsync(WishedAddOn);
        await Expect(AddOns.Tags("Farewell")).ToHaveTextAsync(["DLC", "Digital", "Wishlist"]);

        await AddOns.GotButton("Farewell").ClickAsync();
        var dialog = new AcquireDialogElement(App);
        await dialog.FillAsync("Price paid", "4.99");
        await dialog.AddToCollectionAsync();

        await App.ExpectMessageAsync("'Farewell' is now part of the collection!");
        await Expect(AddOns.Tags("Farewell")).ToContainTextAsync(["DLC", "Digital", "4,99"]);
        await Expect(AddOns.GotButton("Farewell")).ToBeHiddenAsync();
    }

    [Theory]
    [InlineData(GameFormat.Physical, true)]
    [InlineData(GameFormat.Digital, false)]
    public async Task GotAddOn_AsksWhetherItIsSecondhandOnlyWhenPhysical(GameFormat format, bool asked)
    {
        await OpenGameWithAsync(WishedAddOn with { Format = format });

        await AddOns.GotButton("Farewell").ClickAsync();

        var dialog = new AcquireDialogElement(App);
        await Expect(dialog.Field("Price paid")).ToBeVisibleAsync();
        await Expect(dialog.Option("Secondhand")).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Visible = asked });
    }

    [Fact]
    public async Task DeleteAddOn_Confirmed_RemovesOnlyThatOne()
    {
        var user = await OpenGameWithAsync(Items.AddOn("Farewell"), Items.AddOn("Soundtrack"));

        await AddOns.DeleteButton("Farewell").ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Farewell' deleted.");
        await Expect(AddOns.Titles).ToHaveTextAsync(["Soundtrack"]);
        (await user.GetGameAsync("Celeste")).AddOns.Should().ContainSingle(addOn => addOn.Title == "Soundtrack");
    }

    [Fact]
    public async Task DeleteAddOn_Cancelled_KeepsIt()
    {
        var user = await OpenGameWithAsync(Items.AddOn("Farewell"));

        await AddOns.DeleteButton("Farewell").ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Cancel");

        await Expect(AddOns.Titles).ToHaveTextAsync(["Farewell"]);
        (await user.GetGameAsync("Celeste")).AddOns.Should().ContainSingle();
    }

    [Fact]
    public async Task DeleteAddOn_FromItsForm_GoesBackToTheGameWithoutIt()
    {
        var user = await OpenGameWithAsync(Items.AddOn("Farewell"), Items.AddOn("Soundtrack"));

        await AddOns.EditButton("Farewell").ClickAsync();
        await App.Dialog("Farewell").Button("Delete").ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");

        await App.ExpectMessageAsync("'Farewell' deleted.");
        await Expect(App.Dialog("Farewell").Root).ToBeHiddenAsync();
        await Expect(AddOns.Titles).ToHaveTextAsync(["Soundtrack"]);
        (await user.GetGameAsync("Celeste")).AddOns.Should().ContainSingle(addOn => addOn.Title == "Soundtrack");
    }

    [Fact]
    public async Task DeleteAddOn_WhileItIsBeingDeleted_CanNotBeSaved()
    {
        await OpenGameWithAsync(Items.AddOn("Farewell"));
        var goOn = await Page.HoldDeletingAsync();

        await AddOns.EditButton("Farewell").ClickAsync();
        var form = App.Dialog("Farewell");
        await form.Button("Delete").ClickAsync();
        await App.Dialog("Delete").ConfirmAsync("Delete");
        await Expect(form.Button("Save")).ToBeDisabledAsync();
        await Expect(form.Button("Delete")).ToBeDisabledAsync();
        goOn.SetResult();

        await App.ExpectMessageAsync("'Farewell' deleted.");
        await Expect(form.Root).ToBeHiddenAsync();
    }

    [Fact]
    public async Task AddAddOn_HasNothingToDeleteYet()
    {
        await OpenGameWithAsync();

        await AddOns.AddButton.ClickAsync();

        var form = App.Dialog("Add-on for Celeste");
        await Expect(form.Button("Save")).ToBeVisibleAsync();
        await Expect(form.Button("Delete")).ToHaveCountAsync(0);
    }

    /// <summary>Opens the details of the game "Celeste", which has these add-ons.</summary>
    private async Task<TestUser> OpenGameWithAsync(params IEnumerable<AddAddOnRequest> addOns)
    {
        var user = await SignInAsync();
        await user.AddAsync(Items.Game("Celeste"));
        foreach (var addOn in addOns)
            await user.AddAsync("Celeste", addOn);

        await App.OpenAsync("/games");
        await App.OpenDetailsAsync("Celeste");
        return user;
    }
}
