using Microsoft.Extensions.DependencyInjection;

namespace CrewRed.DuplicationWriters;

internal static class Registrations
{
    extension(IServiceCollection services)
    {
        public void AddDuplicationWriters()
        {
            services.AddSingleton<IDuplicationWriter, DuplicationWriter>();
        }
    }
}