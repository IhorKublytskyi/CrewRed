using CrewRed.TaxiDataDistinct.Data.Configurations;
using CrewRed.TaxiDataDistinct.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrewRed.TaxiDataDistinct.Data;

public class TaxiDataHashSetDbContext : DbContext
{
    public DbSet<TaxiDataEntity> TaxiDataEntities { get; set; }
    public DbSet<SourceNameEntity> SourceNameEntities { get; set; }

    public TaxiDataHashSetDbContext(DbContextOptions<TaxiDataHashSetDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TaxiDataEntityConfiguration());
        modelBuilder.ApplyConfiguration(new SourceNameEntityConfiguration());
    }
}