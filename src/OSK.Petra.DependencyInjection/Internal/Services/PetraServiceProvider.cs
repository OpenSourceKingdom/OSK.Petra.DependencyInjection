using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OSK.Petra.DependencyInjection.Ports;
using System;
using System.Linq;

namespace OSK.Petra.DependencyInjection.Internal.Services;

internal class PetraServiceProvider(IServiceProvider servicesProvider, IServiceCollection services) : IGameServiceProvider
{
    #region IGameServiceProvider

    public object GetService(Type serviceType)
        => servicesProvider.GetService(serviceType);

    public IServiceCollection CreateScopedServices()
    {
        var scopedServiceDescriptors = services.Select(descriptor =>
            descriptor.ServiceType.IsGenericTypeDefinition
                ? descriptor.ImplementationType is null ? null : new ServiceDescriptor(descriptor.ServiceType, descriptor.ImplementationType, descriptor.Lifetime)
                : new ServiceDescriptor(descriptor.ServiceType, _ =>
                {
                    var service = servicesProvider.GetService(descriptor.ServiceType);
                    return service;
                }, descriptor.Lifetime)
            )
            .Where(descriptor => descriptor is not null)
            .Select(descriptor => descriptor!);

        var scopedServices = new ServiceCollection();
        foreach (var descriptor in scopedServiceDescriptors)
        {
            scopedServices.Add(descriptor);
        }

        return scopedServices;
    }

    #endregion
}
