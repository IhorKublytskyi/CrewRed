using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewRed.TaxiDataDistinct;

internal class SourceNameEntityConfiguration : IEntityTypeConfiguration<SourceNameEntity>
{
    public void Configure(EntityTypeBuilder<SourceNameEntity> builder)
    {
        builder.ToTable("SourceNameEntities", "taxi_data_distinct");

        builder.HasKey(x => x.Id);
        
        builder
            .HasIndex(x => x.Name)
            .IsUnique();
    }
}