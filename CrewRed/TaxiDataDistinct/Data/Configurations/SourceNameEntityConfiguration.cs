using CrewRed.TaxiDataDistinct.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewRed.TaxiDataDistinct.Data.Configurations;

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