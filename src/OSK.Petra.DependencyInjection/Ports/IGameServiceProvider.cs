using Microsoft.Extensions.DependencyInjection;
using OSK.Hexagonal.MetaData;
using System;
using System.Collections.Generic;

namespace OSK.Petra.DependencyInjection.Ports;

/// <summary>
/// A service provider specific to the Petra code ecosystem that is capable of creating scoped services for potential usage with a game scene configurator
/// </summary>
[HexagonalIntegration(HexagonalIntegrationType.LibraryProvided)]
public interface IGameServiceProvider: IServiceProvider
{
    /// <summary>
    /// Get the service descriptors that the provider is using
    /// </summary>
    /// <returns>The list of service descriptors</returns>
    IReadOnlyCollection<ServiceDescriptor> GetServiceDescriptors();
}
