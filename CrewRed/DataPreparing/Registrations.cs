using Microsoft.Extensions.DependencyInjection;

namespace CrewRed.DataPreparing;

internal static class Registrations
{
    extension(IServiceCollection services)
    {
        public void AddDataPreparer()
        {
            services.AddSingleton<IDataPreparer, DataPreparer>();
        }
    }
}