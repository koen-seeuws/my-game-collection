using System.Data;
using FluentMigrator;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>
/// The owners' own pictures of their games, consoles and accessories (see PictureRow in Infrastructure.EFC). The items'
/// thumbnail URLs stay where they are.
/// </summary>
[Migration(3, "Create the picture tables")]
public sealed class M0003_CreatePictureTables : SchemaMigration
{
    public override void Up()
    {
        CreatePictureTable("GamePictures", itemColumn: "GameId", itemTable: "Games");
        CreatePictureTable("ConsolePictures", itemColumn: "ConsoleId", itemTable: "Consoles");
        CreatePictureTable("AccessoryPictures", itemColumn: "AccessoryId", itemTable: "Accessories");
    }

    public override void Down()
    {
        Delete.Table("AccessoryPictures");
        Delete.Table("ConsolePictures");
        Delete.Table("GamePictures");
    }

    /// <summary>Pictures belong to an item; they go when their item goes.</summary>
    private void CreatePictureTable(string table, string itemColumn, string itemTable)
    {
        IdColumn(Create.Table(table), table)
            .WithColumn("Key").Apply(AsUuid).NotNullable()
            .WithColumn("ContentType").AsString(50).NotNullable()
            .WithColumn("IsThumbnail").AsBoolean().NotNullable()
            .WithColumn("Position").AsInt32().NotNullable()
            .WithColumn(itemColumn).AsInt32().NotNullable()
                .ForeignKey($"FK_{table}_{itemTable}_{itemColumn}", itemTable, "Id").OnDelete(Rule.Cascade);

        Create.Index($"IX_{table}_Key").OnTable(table).OnColumn("Key").Unique();
        Create.Index($"IX_{table}_{itemColumn}").OnTable(table).OnColumn(itemColumn);
    }
}
