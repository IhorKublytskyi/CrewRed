using Microsoft.Extensions.DependencyInjection;

namespace CrewRed.TaxiDataParsers;

internal static class Registrations
{
    extension(IServiceCollection services)
    {
        public void AddTaxiDataParser()
        {
            services.AddSingleton<ITaxiDataParser, TaxiDataParser>();
        }
    }
}