using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.DependencyInjection.Ports;
using System;
using System.Collections.Generic;

namespace OSK.Petra.DependencyInjection.Internal.Services;

internal class PetraServiceProvider(IServiceProvider servicesProvider, IServiceCollection services) : IGameServiceProvider
{
    #region IGameServiceProvider

    public object GetService(Type serviceType)
        => servicesProvider.GetService(serviceType);

    public IReadOnlyCollection<ServiceDescriptor> GetServiceDescriptors()
        => [.. services];

    #endregion
}
