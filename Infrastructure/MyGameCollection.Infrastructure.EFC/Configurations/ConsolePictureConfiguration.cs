using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGameCollection.Infrastructure.EFC.DataModel;

namespace MyGameCollection.Infrastructure.EFC.Configurations;

public class ConsolePictureConfiguration : IEntityTypeConfiguration<ConsolePicture>
{
    public void Configure(EntityTypeBuilder<ConsolePicture> builder)
    {
        builder.ToTable("ConsolePictures");

        builder.ConfigurePictureRow();

        builder.HasOne(p => p.Console)
            .WithMany(i => i.Pictures)
            .HasForeignKey(p => p.ConsoleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
