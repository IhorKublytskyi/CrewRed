using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrewRed.DataStoring;

public class TaxiDataDbContextDesignTimeFactory : IDesignTimeDbContextFactory<TaxiDataDbContext>
{
    public TaxiDataDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<TaxiDataDbContext> optionsBuilder = new();

        optionsBuilder.UseSqlServer("Server=.;Database=TaxiRide;Trusted_Connection=True;");

        return new TaxiDataDbContext(optionsBuilder.Options);
    }
}