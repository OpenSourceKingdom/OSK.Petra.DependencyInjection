using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.DependencyInjection.Internal.Services;
using OSK.Petra.DependencyInjection.Ports;

namespace OSK.Petra.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the <see cref="IGameServiceProvider"/> and related injection services
    /// </summary>
    /// <param name="services">The collection to add the services to</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddGameServiceProvider(this IServiceCollection services)
    {
        services.AddSingleton<IGameServiceProvider>(sp => new PetraServiceProvider(sp, services));

        return services;
    }
}
