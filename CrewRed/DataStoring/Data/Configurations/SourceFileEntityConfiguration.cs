using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewRed.DataStoring.Data.Configurations;

internal class SourceFileEntityConfiguration : IEntityTypeConfiguration<SourceFileEntity>
{
    public void Configure(EntityTypeBuilder<SourceFileEntity> builder)
    {
        builder.ToTable("SourceFile", "taxi_data");

        builder.HasKey(x => x.Id);

        builder
            .HasIndex(x => x.Path);

        builder
            .Property(x => x.Path)
            .HasMaxLength(2048);
    }
}