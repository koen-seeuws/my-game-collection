using FluentMigrator;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>
/// When games, consoles and accessories were added. Nobody knows for the ones there are, so it stays empty for those; their
/// ids still tell in which order they were added.
/// </summary>
[Migration(11, "Add when items were added")]
public sealed class M0011_AddAddedAt : SchemaMigration
{
    private static readonly string[] Tables = ["Games", "Consoles", "Accessories"];

    public override void Up()
    {
        foreach (var table in Tables)
        {
            var addedAt = Alter.Table(table).AddColumn("AddedAt");
            (IsPostgres ? addedAt.AsDateTimeOffset() : addedAt.AsString()).Nullable();
        }
    }

    public override void Down()
    {
        foreach (var table in Tables)
            Delete.Column("AddedAt").FromTable(table);
    }
}
