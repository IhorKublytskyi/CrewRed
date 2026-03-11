using CrewRed.DataStoring.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CrewRed.DataStoring.Data;

public class TaxiDataDbContext : DbContext
{
    public DbSet<TaxiRideEntity> TaxiDataEntities { get; set; }
    public DbSet<SourceFileEntity> SourceNameEntities { get; set; }

    public TaxiDataDbContext(DbContextOptions<TaxiDataDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TaxiRideEntityConfiguration());
        modelBuilder.ApplyConfiguration(new SourceFileEntityConfiguration());
    }
}