using FluentMigrator.Runner;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using MyGameCollection.Infrastructure.EFC;
using MyGameCollection.Infrastructure.Identity;
using MyGameCollection.Infrastructure.Migrations;

namespace MyGameCollection.Tests.UnitTests;

/// <summary>
/// The FluentMigrator migrations against the schema EF Core expects (on SQLite): a change to the EF Core model that
/// isn't matched by a migration makes these fail.
/// </summary>
public sealed class DatabaseMigrationTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("mgc-migrations-").FullName;

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public void Migrations_create_the_schema_entity_framework_expects()
    {
        var expected = ConnectionString("ef.db");
        CreateWithEntityFramework(expected);
        var migrated = ConnectionString("migrated.db");

        DatabaseMigrator.MigrateUp(migrated, DatabaseProvider.Sqlite);

        DescribeSchema(migrated).Should().Equal(DescribeSchema(expected));
    }

    [Fact]
    public void Migrations_bring_a_database_created_before_the_migrations_up_to_date()
    {
        var database = ConnectionString("existing.db");
        CreateWithEntityFramework(database);
        var expected = DescribeSchema(database);
        UndoTheChangesSinceTheMigrations(database);
        var migrated = ConnectionString("migrated.db");
        DatabaseMigrator.MigrateUp(migrated, DatabaseProvider.Sqlite);

        DatabaseMigrator.MigrateUp(database, DatabaseProvider.Sqlite);

        DescribeSchema(database).Should().Equal(expected);
        AppliedVersions(database).Should().Equal(AppliedVersions(migrated));
    }

    [Fact]
    public void Migrating_twice_changes_nothing()
    {
        var database = ConnectionString("twice.db");
        DatabaseMigrator.MigrateUp(database, DatabaseProvider.Sqlite);
        var once = DescribeSchema(database);
        var versions = AppliedVersions(database);

        DatabaseMigrator.MigrateUp(database, DatabaseProvider.Sqlite);

        DescribeSchema(database).Should().Equal(once);
        AppliedVersions(database).Should().NotBeEmpty().And.Equal(versions);
    }

    [Fact]
    public void Somebody_can_save_while_somebody_else_is_reading()
    {
        var database = ConnectionString("overlap.db");
        DatabaseMigrator.MigrateUp(database, DatabaseProvider.Sqlite);

        using var reading = new SqliteConnection(database);
        reading.Open();
        using var read = reading.CreateCommand();
        read.CommandText = "SELECT \"Version\" FROM \"VersionInfo\"";
        using var reader = read.ExecuteReader();
        reader.Read();

        using var saving = new SqliteConnection(database);
        saving.Open();
        using var save = saving.CreateCommand();
        save.CommandTimeout = 1;
        save.CommandText = "DELETE FROM \"VersionInfo\"";

        save.Invoking(c => c.ExecuteNonQuery()).Should().NotThrow("the write-ahead log is on");
    }

    [Fact]
    public void When_the_items_there_are_were_added_is_not_known()
    {
        var database = ConnectionString("added-at.db");
        Migrate(database, runner => runner.MigrateUp(10));
        var before = DescribeSchema(database);
        Execute(database, """
            INSERT INTO "GameCollections" ("Id", "Owner") VALUES (1, 'ALICE');
            INSERT INTO "Games" ("Key", "Title", "Platform", "Genres", "Developers", "Publishers", "Format",
                    "SinglePlayer", "Multiplayer", "CouchCoop", "OnlineCoop", "SplitScreen", "Region", "Condition", "Completeness", "Status", "GameCollectionId")
                VALUES ('11111111-1111-1111-1111-111111111111', 'Celeste', 'PC', '[]', '[]', '[]', 'Digital',
                    1, 0, 0, 0, 0, 'Pal', 'Good', 'Loose', 'Owned', 1);
            INSERT INTO "Consoles" ("Key", "Name", "Manufacturer", "Region", "Condition", "Completeness", "Status", "GameCollectionId")
                VALUES ('22222222-2222-2222-2222-222222222222', 'GameCube', 'Nintendo', 'Pal', 'Good', 'Loose', 'Owned', 1);
            INSERT INTO "Accessories" ("Key", "Name", "Type", "Quantity", "Region", "Condition", "Completeness", "Status", "GameCollectionId")
                VALUES ('33333333-3333-3333-3333-333333333333', 'WaveBird', 'Controller', 1, 'Pal', 'Good', 'Loose', 'Owned', 1);
            """);

        DatabaseMigrator.MigrateUp(database, DatabaseProvider.Sqlite);
        Texts(database, """SELECT "AddedAt" FROM "Games" UNION ALL SELECT "AddedAt" FROM "Consoles" UNION ALL SELECT "AddedAt" FROM "Accessories" """)
            .Should().Equal(null, null, null);
        Migrate(database, runner => runner.MigrateDown(10));

        DescribeSchema(database).Should().Equal(before);
        Texts(database, """SELECT "Title" FROM "Games" UNION ALL SELECT "Name" FROM "Consoles" UNION ALL SELECT "Name" FROM "Accessories" """)
            .Should().Equal("Celeste", "GameCube", "WaveBird");
    }

    private static void Migrate(string connectionString, Action<IMigrationRunner> migrate)
    {
        using var services = new ServiceCollection().AddFluentMigratorCore()
            .ConfigureRunner(runner => runner.AddSQLite().WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(DatabaseMigrator).Assembly).For.Migrations())
            .BuildServiceProvider();
        migrate(services.GetRequiredService<IMigrationRunner>());
    }

    private static void Execute(string connectionString, string sql)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    private static List<string?> Texts(string connectionString, string sql)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        var texts = new List<string?>();
        while (reader.Read())
            texts.Add(reader.IsDBNull(0) ? null : reader.GetString(0));
        return texts;
    }

    private string ConnectionString(string fileName) => $"Data Source={Path.Combine(_directory, fileName)}";

    /// <summary>How the app created its tables before there were migrations.</summary>
    private static void CreateWithEntityFramework(string connectionString)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<GameCollectionDbContext>(options => options.UseSqlite(connectionString));
        services.AddAccountServices(options => options.UseSqlite(connectionString));
        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        // The game tables first: EnsureCreated does nothing once the database has any table.
        scope.ServiceProvider.GetRequiredService<GameCollectionDbContext>().Database.EnsureCreated();
        scope.ServiceProvider.GetRequiredService<AccountsDbContext>()
            .GetService<IRelationalDatabaseCreator>().CreateTables();
    }

    /// <summary>Entity Framework creates today's tables; this is what they looked like back then.</summary>
    private static void UndoTheChangesSinceTheMigrations(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            ALTER TABLE "Games" DROP COLUMN "AddedAt";
            ALTER TABLE "Consoles" DROP COLUMN "AddedAt";
            ALTER TABLE "Accessories" DROP COLUMN "AddedAt";
            DROP TABLE "Registrations"; DROP TABLE "EmailChanges"; DROP TABLE "PreviousEmails";
            DROP TABLE "GamePictures"; DROP TABLE "ConsolePictures"; DROP TABLE "AccessoryPictures"; DROP TABLE "CollectionMembers";
            ALTER TABLE "Games" ADD COLUMN "Position" INTEGER NOT NULL DEFAULT 0;
            ALTER TABLE "Consoles" ADD COLUMN "Position" INTEGER NOT NULL DEFAULT 0;
            ALTER TABLE "Accessories" ADD COLUMN "Position" INTEGER NOT NULL DEFAULT 0;
            ALTER TABLE "Invites" DROP COLUMN "Email";
            ALTER TABLE "Invites" DROP COLUMN "EmailedAt";
            ALTER TABLE "AspNetUsers" DROP COLUMN "PasswordResetSentAt";
            ALTER TABLE "AspNetUsers" DROP COLUMN "CapitaliseNames";
            """;
        command.ExecuteNonQuery();
    }

    /// <summary>Every table's columns, keys, indexes and foreign keys, one line each (FluentMigrator's VersionInfo left out).</summary>
    private static List<string> DescribeSchema(string connectionString)
    {
        const string sql = """
            SELECT 'table ' || m.name || ' autoincrement=' || (m.sql LIKE '%AUTOINCREMENT%')
            FROM sqlite_master m WHERE m.type = 'table'
            UNION ALL
            SELECT 'column ' || m.name || '.' || c.name || ' ' || c.type || ' notnull=' || c."notnull" || ' pk=' || c.pk
            FROM sqlite_master m, pragma_table_info(m.name) c WHERE m.type = 'table'
            UNION ALL
            SELECT 'index ' || m.name || '.' || i.name || ' unique=' || i."unique" || ' on '
                   || (SELECT group_concat(ii.name, ',') FROM pragma_index_info(i.name) ii)
            FROM sqlite_master m, pragma_index_list(m.name) i WHERE m.type = 'table' AND i.origin = 'c'
            UNION ALL
            SELECT 'foreign key ' || m.name || '.' || f."from" || ' -> ' || f."table" || '.' || f."to" || ' on delete ' || f.on_delete
            FROM sqlite_master m, pragma_foreign_key_list(m.name) f WHERE m.type = 'table'
            """;

        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        var lines = new List<string>();
        while (reader.Read())
            lines.Add(reader.GetString(0));

        return lines
            .Where(line => !line.Contains("VersionInfo") && !line.Contains("sqlite_sequence"))
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    private static List<long> AppliedVersions(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """SELECT "Version" FROM "VersionInfo" ORDER BY "Version" """;
        using var reader = command.ExecuteReader();

        var versions = new List<long>();
        while (reader.Read())
            versions.Add(reader.GetInt64(0));
        return versions;
    }
}
