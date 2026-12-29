using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MyGameCollection.Infrastructure.EFC.DataModel;

namespace MyGameCollection.Infrastructure.EFC.Configurations;

/// <summary>Maps the columns shared by games, consoles, accessories and add-ons (each still gets its own table).</summary>
internal static class CollectionItemConfiguration
{
    public static void ConfigureCollectionItem<TItem>(this EntityTypeBuilder<TItem> builder) where TItem : CollectionItem
    {
        builder.ConfigureItemRow();
        builder.Property(i => i.Region).HasConversion<string>().HasMaxLength(20);

        // Stored in UTC; SQLite forgets the kind, so restore it when reading.
        builder.Property(i => i.AddedAt).HasConversion(new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(), v => DateTime.SpecifyKind(v, DateTimeKind.Utc)));

        builder.HasOne(i => i.GameCollection)
            .WithMany()
            .HasForeignKey(i => i.GameCollectionId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }

    public static void ConfigureItemRow<TItem>(this EntityTypeBuilder<TItem> builder) where TItem : ItemRow
    {
        builder.HasKey(i => i.Id);
        builder.HasIndex(i => i.Key).IsUnique();

        // Enums are stored by name so the database stays readable.
        builder.Property(i => i.Condition).HasConversion<string>().HasMaxLength(20);
        builder.Property(i => i.Completeness).HasConversion<string>().HasMaxLength(20);
        builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(i => i.PurchaseOrigin).HasConversion<string>().HasMaxLength(20);

        builder.Property(i => i.PurchasePrice).HasPrecision(10, 2);
        builder.Property(i => i.Notes).HasMaxLength(2000);
        builder.Property(i => i.ThumbnailUrl).HasMaxLength(500);
    }
}
