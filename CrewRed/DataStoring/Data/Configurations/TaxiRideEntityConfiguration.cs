using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CrewRed.DataStoring.Data.Configurations;

internal class TaxiRideEntityConfiguration : IEntityTypeConfiguration<TaxiRideEntity>
{
    public void Configure(EntityTypeBuilder<TaxiRideEntity> builder)
    {
        builder.ToTable("TaxiRide", "taxi_data");

        builder.HasKey(x => x.Id);

        builder
            .HasIndex(x => x.TipAmount)
            .IncludeProperties(x => x.PuLocationId);
        
        builder.HasIndex(x => x.TravelingTime);
        
        builder.HasIndex(x => x.TripDistance);

        builder
            .Property(x => x.StoreAndFwdFlag)
            .HasMaxLength(3);
        
        builder
            .Property(x => x.TravelingTime)
            .HasConversion(x => (int)x.TotalSeconds, x => TimeSpan.FromSeconds(x));
        
        builder
            .HasOne(x => x.SourceFileEntity)
            .WithMany(x => x.TaxiDataEntities)
            .HasForeignKey(x => x.SourceNameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}