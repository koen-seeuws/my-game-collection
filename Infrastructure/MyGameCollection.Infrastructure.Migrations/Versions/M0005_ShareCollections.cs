using System.Data;
using FluentMigrator;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>
/// Who a collection is shared with, and a version for everything that several people can change at the same time now.
/// </summary>
[Migration(5, "Share collections")]
public sealed class M0005_ShareCollections : SchemaMigration
{
    private static readonly string[] ItemTables = ["Games", "Consoles", "Accessories", "AddOns"];

    public override void Up()
    {
        IdColumn(Create.Table("CollectionMembers"), "CollectionMembers")
            .WithColumn("UserId").AsString(256).NotNullable()
            .WithColumn("Role").AsString(20).NotNullable()
            .WithColumn("GameCollectionId").AsInt32().NotNullable()
                .ForeignKey("FK_CollectionMembers_GameCollections_GameCollectionId", "GameCollections", "Id").OnDelete(Rule.Cascade);

        Create.Index("IX_CollectionMembers_GameCollectionId_UserId").OnTable("CollectionMembers")
            .OnColumn("GameCollectionId").Ascending()
            .OnColumn("UserId").Ascending()
            .WithOptions().Unique();
        Create.Index("IX_CollectionMembers_UserId").OnTable("CollectionMembers").OnColumn("UserId");

        foreach (var table in ItemTables)
            Alter.Table(table).AddColumn("Version").AsInt32().NotNullable().WithDefaultValue(0);
    }

    public override void Down()
    {
        foreach (var table in ItemTables)
            Delete.Column("Version").FromTable(table);

        Delete.Table("CollectionMembers");
    }
}
