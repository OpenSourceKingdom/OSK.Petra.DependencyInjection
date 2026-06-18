using Microsoft.Extensions.DependencyInjection;
using OSK.Hexagonal.MetaData;
using System;

namespace OSK.Petra.DependencyInjection.Ports;

/// <summary>
/// A service provider specific to the Petra code ecosystem that is capable of creating scoped services for potential usage with a game scene configurator
/// </summary>
[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided)]
public interface IGameServiceProvider: IServiceProvider
{
    /// <summary>
    /// Creates a scoped <see cref="IServiceCollection"/> that utilizes the internal service descriptors that the currnet provider possesses. This allows for creating new service provides
    /// that can utilize services from another. Similar to a fallback mechanism, services not in the new service provider built from this service collection will be able to get the services
    /// directly from this one. 
    /// </summary>
    /// <returns>A new service collection that contains the previous</returns>
    IServiceCollection CreateScopedServices();
}
