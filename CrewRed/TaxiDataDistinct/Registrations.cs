using Cocona.Builder;
using CrewRed.TaxiDataDistinct.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrewRed.TaxiDataDistinct;

internal static class Registrations
{
    extension(CoconaAppBuilder builder)
    {
        public void AddTaxiDataHashSet()
        {
            var connectionString = builder.Configuration.GetConnectionString("TaxiDataHashSetDbContext");

            builder.Services.AddDbContextFactory<TaxiDataHashSetDbContext>(options =>
            {
                SqlServerDbContextOptionsExtensions.UseSqlServer(options, connectionString);
            });

            builder.Services.AddScoped<ITaxiDataHashSet, TaxiDataHashSet>();
        }
    }
}