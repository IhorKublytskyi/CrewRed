using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrewRed.TaxiDataDistinct.Data;

public class TaxiDataHashSetDbContextDesignTimeFactory: IDesignTimeDbContextFactory<TaxiDataHashSetDbContext>
{
    public TaxiDataHashSetDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<TaxiDataHashSetDbContext> optionsBuilder = new();

        optionsBuilder.UseSqlServer("Server=.;Database=TaxiHashSet;Trusted_Connection=True;");

        return new TaxiDataHashSetDbContext(optionsBuilder.Options);
    }
}