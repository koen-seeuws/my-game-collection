using FluentMigrator;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>
/// Games, consoles and accessories are stored one by one, so they no longer have a place in a list. Their ids are in the
/// order they were added. Add-ons and pictures keep their position.
/// </summary>
[Migration(4, "Drop the positions of games, consoles and accessories")]
public sealed class M0004_DropItemPositions : SchemaMigration
{
    private static readonly string[] Tables = ["Games", "Consoles", "Accessories"];

    public override void Up()
    {
        foreach (var table in Tables)
            Delete.Column("Position").FromTable(table);
    }

    public override void Down()
    {
        foreach (var table in Tables)
        {
            Alter.Table(table).AddColumn("Position").AsInt32().NotNullable().WithDefaultValue(0);
            // Where they were: counted from 0 per collection.
            Execute.Sql($"""
                UPDATE "{table}" SET "Position" = (
                    SELECT COUNT(*) FROM "{table}" earlier
                    WHERE earlier."GameCollectionId" = "{table}"."GameCollectionId" AND earlier."Id" < "{table}"."Id")
                """);
        }
    }
}
