using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGameCollection.Infrastructure.EFC.DataModel;

namespace MyGameCollection.Infrastructure.EFC.Configurations;

public class CollectionMemberConfiguration : IEntityTypeConfiguration<CollectionMember>
{
    public void Configure(EntityTypeBuilder<CollectionMember> builder)
    {
        builder.ToTable("CollectionMembers");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.UserId).HasMaxLength(256).IsRequired();
        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(m => new { m.GameCollectionId, m.UserId }).IsUnique();
        // To find what is shared with somebody.
        builder.HasIndex(m => m.UserId);

        builder.HasOne(m => m.GameCollection)
            .WithMany(c => c.Members)
            .HasForeignKey(m => m.GameCollectionId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
