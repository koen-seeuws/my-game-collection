using FluentMigrator;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>Items and add-ons no longer have a version: of two changes to the same thing, the last one is kept.</summary>
[Migration(6, "Drop the versions of items and add-ons")]
public sealed class M0006_DropItemVersions : SchemaMigration
{
    private static readonly string[] Tables = ["Games", "Consoles", "Accessories", "AddOns"];

    public override void Up()
    {
        foreach (var table in Tables)
            Delete.Column("Version").FromTable(table);
    }

    public override void Down()
    {
        foreach (var table in Tables)
            Alter.Table(table).AddColumn("Version").AsInt32().NotNullable().WithDefaultValue(0);
    }
}
