using CrewRed.TaxiDataDistinct.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewRed.TaxiDataDistinct.Data.Configurations;

internal class TaxiDataEntityConfiguration : IEntityTypeConfiguration<TaxiDataEntity>
{
    public void Configure(EntityTypeBuilder<TaxiDataEntity> builder)
    {
        builder.ToTable("TaxiDataEntities", "taxi_data_distinct");

        builder.HasKey(x => x.Id);
        
        builder
            .HasIndex(x => new { x.SourceNameId, x.Pickup, x.DropOff, x.PassengerCount })
            .IsUnique();
        
        builder
            .HasOne(x => x.SourceNameEntity)
            .WithMany(x => x.TaxiDataEntities)
            .HasForeignKey(x => x.SourceNameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}