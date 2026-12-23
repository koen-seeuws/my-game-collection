using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MyGameCollection.Core.Domain;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.EFC.Repositories;
using MyGameCollection.Infrastructure.Migrations;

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
    public async Task A_game_added_in_the_meantime_is_kept()
    {
        await SaveAsync(collection => collection.AddGame("Super Metroid", "Super Nintendo"));

        await using var firstTab = new GameCollectionDbContext(_options);
        await using var secondTab = new GameCollectionDbContext(_options);
        var first = await new GameCollectionRepository(firstTab).GetAsync(GameCollectionBuilder.Owner);
        var second = await new GameCollectionRepository(secondTab).GetAsync(GameCollectionBuilder.Owner);

        first!.AddGame("Star Fox", "Super Nintendo");
        second!.AddGame("F-Zero", "Super Nintendo");
        await new GameCollectionRepository(firstTab).SaveAsync(first);
        await new GameCollectionRepository(secondTab).SaveAsync(second);

        (await LoadAsync()).Games.Select(g => g.Title).Should().BeEquivalentTo("Super Metroid", "Star Fox", "F-Zero");
    }

    [Fact]
    public async Task An_aggregate_that_was_not_loaded_first_replaces_what_is_stored()
    {
        await SaveAsync(collection => collection.AddGame("Super Metroid", "Super Nintendo"));

        await using (var dbContext = new GameCollectionDbContext(_options))
            await new GameCollectionRepository(dbContext).SaveAsync(new GameCollection { AggregateKey = GameCollectionBuilder.Owner.ToUpper() });

        (await LoadAsync()).Games.Should().BeEmpty();
    }

    private async Task SaveAsync(Action<GameCollection> change)
    {
        await using var dbContext = new GameCollectionDbContext(_options);
        var repository = new GameCollectionRepository(dbContext);
        var collection = await repository.GetAsync(GameCollectionBuilder.Owner);
        change(collection!);
        await repository.SaveAsync(collection!);
    }

    private async Task<GameCollection> LoadAsync()
    {
        await using var dbContext = new GameCollectionDbContext(_options);
        return (await new GameCollectionRepository(dbContext).GetAsync(GameCollectionBuilder.Owner))!;
    }
}
