using Cocona.Builder;
using CrewRed.DataStoring.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrewRed.DataStoring;

internal static class Registrations
{
    extension(CoconaAppBuilder builder)
    {
        public void AddTaxiDataStorage()
        {
            var connectionString = builder.Configuration.GetConnectionString("TaxiDataDbContext");

            builder.Services.AddDbContextFactory<TaxiDataDbContext>(options =>
            {
                SqlServerDbContextOptionsExtensions.UseSqlServer(options, connectionString);
            });

            builder.Services.AddScoped<IDataStorage, DataStorage>();
        }
    }
}