using System.Data;
using FluentMigrator;
using FluentMigrator.Builders.Create.Table;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>The game collections and everything in them (see the EF Core configurations in Infrastructure.EFC).</summary>
[Migration(1, "Create the game collection tables")]
public sealed class M0001_CreateGameCollectionTables : SchemaMigration
{
    public override void Up()
    {
        // Databases from before the migrations already have these tables (EnsureCreated): keep them as they are.
        if (Schema.Table("GameCollections").Exists())
            return;

        IdColumn(Create.Table("GameCollections"), "GameCollections")
            .WithColumn("Owner").AsString(256).NotNullable();

        CollectionItemColumns(IdColumn(Create.Table("Games"), "Games"), "Games")
            .WithColumn("Title").AsString(200).NotNullable()
            .WithColumn("Platform").AsString(100).NotNullable()
            .WithColumn("Edition").AsString(100).Nullable()
            .WithColumn("Genres").Apply(AsStringList).NotNullable()
            .WithColumn("Developers").Apply(AsStringList).NotNullable()
            .WithColumn("Publishers").Apply(AsStringList).NotNullable()
            .WithColumn("Series").AsString(100).Nullable()
            .WithColumn("Type").AsString(20).Nullable()
            .WithColumn("AgeRating").AsString(100).Nullable()
            .WithColumn("Format").AsString(20).NotNullable()
            .WithColumn("PlayStatus").AsString(20).Nullable()
            .WithColumn("CompletedOn").Apply(AsDay).Nullable()
            .WithColumn("SinglePlayer").AsBoolean().NotNullable()
            .WithColumn("Multiplayer").AsBoolean().NotNullable()
            .WithColumn("MaxLocalPlayers").AsInt32().Nullable()
            .WithColumn("MaxOnlinePlayers").AsInt32().Nullable()
            .WithColumn("CouchCoop").AsBoolean().NotNullable()
            .WithColumn("OnlineCoop").AsBoolean().NotNullable()
            .WithColumn("SplitScreen").AsBoolean().NotNullable();

        CollectionItemColumns(IdColumn(Create.Table("Consoles"), "Consoles"), "Consoles")
            .WithColumn("Name").AsString(200).NotNullable()
            .WithColumn("Manufacturer").AsString(100).NotNullable()
            .WithColumn("Model").AsString(100).Nullable()
            .WithColumn("Colour").AsString(100).Nullable();

        CollectionItemColumns(IdColumn(Create.Table("Accessories"), "Accessories"), "Accessories")
            .WithColumn("Name").AsString(200).NotNullable()
            .WithColumn("Type").AsString(20).NotNullable()
            .WithColumn("Platform").AsString(100).Nullable()
            .WithColumn("Manufacturer").AsString(100).Nullable()
            .WithColumn("Model").AsString(100).Nullable()
            .WithColumn("Colour").AsString(100).Nullable()
            .WithColumn("Quantity").AsInt32().NotNullable();

        // Add-ons belong to a game rather than to the collection; they go when their game goes.
        ItemRowColumns(IdColumn(Create.Table("AddOns"), "AddOns"))
            .WithColumn("GameId").AsInt32().NotNullable()
                .ForeignKey("FK_AddOns_Games_GameId", "Games", "Id").OnDelete(Rule.Cascade)
            .WithColumn("Title").AsString(200).NotNullable()
            .WithColumn("Type").AsString(20).NotNullable()
            .WithColumn("Format").AsString(20).NotNullable();

        Create.Index("IX_GameCollections_Owner").OnTable("GameCollections").OnColumn("Owner").Unique();
        foreach (var table in new[] { "Games", "Consoles", "Accessories" })
        {
            Create.Index($"IX_{table}_GameCollectionId").OnTable(table).OnColumn("GameCollectionId");
            Create.Index($"IX_{table}_Key").OnTable(table).OnColumn("Key").Unique();
        }
        Create.Index("IX_AddOns_GameId").OnTable("AddOns").OnColumn("GameId");
        Create.Index("IX_AddOns_Key").OnTable("AddOns").OnColumn("Key").Unique();
    }

    public override void Down()
    {
        Delete.Table("AddOns");
        Delete.Table("Accessories");
        Delete.Table("Consoles");
        Delete.Table("Games");
        Delete.Table("GameCollections");
    }

    /// <summary>The columns of games, consoles and accessories: an item that belongs to a collection directly.</summary>
    private ICreateTableColumnOptionOrWithColumnSyntax CollectionItemColumns(
        ICreateTableColumnOptionOrWithColumnSyntax table, string tableName) =>
        ItemRowColumns(table)
            .WithColumn("Region").AsString(20).NotNullable()
            .WithColumn("GameCollectionId").AsInt32().NotNullable()
                .ForeignKey($"FK_{tableName}_GameCollections_GameCollectionId", "GameCollections", "Id")
                .OnDelete(Rule.Cascade);

    /// <summary>The columns of everything that is owned or wished for (see ItemRow in Infrastructure.EFC).</summary>
    private ICreateTableColumnOptionOrWithColumnSyntax ItemRowColumns(ICreateTableColumnOptionOrWithColumnSyntax table) =>
        table
            .WithColumn("Key").Apply(AsUuid).NotNullable()
            .WithColumn("CatalogId").AsInt64().Nullable()
            .WithColumn("Condition").AsString(20).NotNullable()
            .WithColumn("Completeness").AsString(20).NotNullable()
            .WithColumn("Status").AsString(20).NotNullable()
            .WithColumn("ReleaseYear").AsInt32().Nullable()
            .WithColumn("ReleaseMonth").AsInt32().Nullable()
            .WithColumn("ReleaseDay").AsInt32().Nullable()
            .WithColumn("PurchaseDate").Apply(AsDay).Nullable()
            .WithColumn("PurchasePrice").Apply(AsMoney).Nullable()
            .WithColumn("PurchaseOrigin").AsString(20).Nullable()
            .WithColumn("Notes").AsString(2000).Nullable()
            .WithColumn("ThumbnailUrl").AsString(500).Nullable()
            .WithColumn("Position").AsInt32().NotNullable();
}
