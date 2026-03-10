using Microsoft.Extensions.DependencyInjection;

namespace CrewRed.CsvReaders;

internal static class Registrations
{
    extension(IServiceCollection services)
    {
        public void AddCsvReader()
        {
            services.AddSingleton<ICsvReader, DefaultCsvReader>();
        }
    }
}