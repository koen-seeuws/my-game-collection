using FluentMigrator;

namespace MyGameCollection.Infrastructure.Migrations.Versions;

/// <summary>Who wants every word in the name of an item to start with a capital letter.</summary>
[Migration(12, "Add capitalise names")]
public sealed class M0012_AddCapitaliseNames : SchemaMigration
{
    public override void Up() =>
        Alter.Table("AspNetUsers").AddColumn("CapitaliseNames").AsBoolean().NotNullable().WithDefaultValue(false);

    public override void Down() => Delete.Column("CapitaliseNames").FromTable("AspNetUsers");
}
