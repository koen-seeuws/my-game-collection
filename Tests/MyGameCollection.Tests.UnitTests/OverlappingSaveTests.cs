using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Core.Domain;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.EFC.Repositories;
using MyGameCollection.Infrastructure.Migrations;
using static MyGameCollection.Tests.UnitTests.ItemBuilder;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// Two saves that overlap, e.g. from two tabs. Without a transaction around them, SQLite lets them interleave like
/// PostgreSQL does in production (read committed).
/// </summary>
public sealed class OverlappingSaveTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("mgc-overlapping-saves-").FullName;
    private readonly DbContextOptions<GameCollectionDbContext> _options;

    public OverlappingSaveTests()
    {
        var connectionString = $"Data Source={Path.Combine(_folder, "games.db")}";
        DatabaseMigrator.MigrateUp(connectionString, DatabaseProvider.Sqlite);
        _options = new DbContextOptionsBuilder<GameCollectionDbContext>().UseSqlite(connectionString).Options;
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task Add_ons_that_two_tabs_add_to_a_game_are_both_kept()
    {
        var game = SomeGame("The Witcher 3").AddAddOn("Gwent cards");
        await SaveAsync(game);

        await using var firstTab = new GameCollectionDbContext(_options);
        await using var secondTab = new GameCollectionDbContext(_options);
        var first = await new GameRepository(firstTab).GetAsync(game.Key);
        var second = await new GameRepository(secondTab).GetAsync(game.Key);

        await new GameRepository(firstTab).SaveAsync(first!.AddAddOn("Hearts of Stone"));
        await new GameRepository(secondTab).SaveAsync(second!.AddAddOn("Blood and Wine"));

        (await LoadAsync(game.Key)).AddOns.Select(a => a.Title).Should().BeEquivalentTo("Gwent cards", "Hearts of Stone", "Blood and Wine");
    }

    [Fact]
    public async Task Of_two_changes_to_the_same_details_only_the_first_is_saved()
    {
        var game = SomeGame("The Witcher 3");
        await SaveAsync(game);

        await using var firstTab = new GameCollectionDbContext(_options);
        await using var secondTab = new GameCollectionDbContext(_options);
        var first = await new GameRepository(firstTab).GetAsync(game.Key);
        var second = await new GameRepository(secondTab).GetAsync(game.Key);

        await new GameRepository(firstTab).SaveAsync(first! with { Notes = "Lent to Ann." });
        await new GameRepository(secondTab).Awaiting(r => r.SaveAsync(second! with { Notes = "Lent to Bob." }))
            .Should().ThrowAsync<InvalidOperationException>();

        var saved = await LoadAsync(game.Key);
        saved.Notes.Should().Be("Lent to Ann.");
        saved.Version.Should().Be(first!.Version + 1);
    }

    [Fact]
    public async Task A_game_that_changed_after_it_was_loaded_is_not_deleted_or_brought_back()
    {
        var game = SomeGame("The Witcher 3");
        await SaveAsync(game);

        await using var firstTab = new GameCollectionDbContext(_options);
        await using var secondTab = new GameCollectionDbContext(_options);
        await using var thirdTab = new GameCollectionDbContext(_options);
        var first = await new GameRepository(firstTab).GetAsync(game.Key);
        var second = await new GameRepository(secondTab).GetAsync(game.Key);
        await new GameRepository(firstTab).SaveAsync(first! with { Notes = "Lent to Ann." });

        await new GameRepository(secondTab).Awaiting(r => r.DeleteAsync(second!)).Should().ThrowAsync<InvalidOperationException>();

        var third = await new GameRepository(thirdTab).GetAsync(game.Key);
        await using (var other = new GameCollectionDbContext(_options))
            await new GameRepository(other).DeleteAsync(game);
        await new GameRepository(thirdTab).Awaiting(r => r.SaveAsync(third! with { Notes = "Lent to Bob." }))
            .Should().ThrowAsync<InvalidOperationException>();

        await using var dbContext = new GameCollectionDbContext(_options);
        (await new GameRepository(dbContext).GetAsync(game.Key)).Should().BeNull();
    }

    [Fact]
    public async Task Saving_without_a_change_keeps_the_version()
    {
        var game = SomeGame("The Witcher 3");
        await SaveAsync(game);

        await using (var dbContext = new GameCollectionDbContext(_options))
        {
            var repository = new GameRepository(dbContext);
            await repository.SaveAsync((await repository.GetAsync(game.Key))!);
        }

        (await LoadAsync(game.Key)).Version.Should().Be(game.Version);
    }

    [Fact]
    public async Task A_game_that_was_not_loaded_first_replaces_what_is_stored()
    {
        var game = SomeGame("The Witcher 3");
        await SaveAsync(game.AddAddOn("Hearts of Stone"));

        await SaveAsync(game);

        (await LoadAsync(game.Key)).AddOns.Should().BeEmpty();
    }

    private async Task SaveAsync(Game game)
    {
        await using var dbContext = new GameCollectionDbContext(_options);
        await new GameRepository(dbContext).SaveAsync(game);
    }

    private async Task<Game> LoadAsync(Guid key)
    {
        await using var dbContext = new GameCollectionDbContext(_options);
        return (await new GameRepository(dbContext).GetAsync(key))!;
    }
}
