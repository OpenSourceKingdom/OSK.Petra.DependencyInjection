using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.DependencyInjection.UnitTests._Helpers;
using PetraProvider = OSK.Petra.DependencyInjection.Internal.Services.PetraServiceProvider;

namespace OSK.Petra.DependencyInjection.UnitTests.Internal.Services;

public class PetraServiceProviderTests
{
    #region Variables

    private readonly IServiceProvider _rootProvider;
    private readonly IServiceCollection _rootServices;
    private readonly PetraProvider _provider;

    #endregion

    #region Constructors

    public PetraServiceProviderTests()
    {
        _rootServices = new ServiceCollection();
        _rootServices.AddSingleton<ITestService>(new TestService());
        _rootServices.AddSingleton<IFakeService>(new FakeService());
        
        _rootProvider = _rootServices.BuildServiceProvider();

        _provider = new PetraProvider(_rootProvider, _rootServices);
    }

    #endregion

    #region GetService_RegisteredService_ReturnsService

    [Fact]
    public void GetService_MultipleRegisteredServices_ReturnsCorrectService()
    {
        // Act
        var testService = _provider.GetService(typeof(ITestService));
        var fakeService = _provider.GetService(typeof(IFakeService));

        // Assert
        Assert.NotNull(testService);
        Assert.IsAssignableFrom<ITestService>(testService);

        Assert.NotNull(fakeService);
        Assert.IsAssignableFrom<IFakeService>(fakeService);

        Assert.NotSame(testService, fakeService);
    }

    [Fact]
    public void GetService_UnregisteredService_ReturnsNull()
    {
        // Act
        var service = _provider.GetService(typeof(INotRegisteredService));

        // Assert
        Assert.Null(service);
    }

    #endregion

    #region CreateScopedServices

    [Fact]
    public void CreateScopedServices_ContainsAllRegisteredServiceDescriptors()
    {
        // Act
        var scopedServices = _provider.CreateScopedServices();
        var serviceTypes = scopedServices.Select(d => d.ServiceType).ToList();

        // Assert
        Assert.Contains(typeof(ITestService), serviceTypes);
        Assert.Contains(typeof(IFakeService), serviceTypes);
    }

    [Fact]
    public void CreateScopedServices_ScopedServiceProvider_ResolvesServicesFromRoot()
    {
        // Act
        var scopedServices = _provider.CreateScopedServices();
        var scopedProvider = scopedServices.BuildServiceProvider();
        var testService = scopedProvider.GetRequiredService<ITestService>();
        var fakeService = scopedProvider.GetRequiredService<IFakeService>();

        // Assert
        Assert.NotNull(testService);
        Assert.NotNull(fakeService);
    }

    [Fact]
    public void CreateScopedServices_ScopedServiceProvider_ReturnsSameInstanceAsRoot()
    {
        // Act
        var scopedServices = _provider.CreateScopedServices();
        var scopedProvider = scopedServices.BuildServiceProvider();
        var rootTestService = (ITestService)_rootProvider.GetService(typeof(ITestService))!;
        var scopedTestService = (ITestService)scopedProvider.GetService(typeof(ITestService))!;

        // Assert
        Assert.Same(rootTestService, scopedTestService);
    }

    [Fact]
    public void CreateScopedServices_MultipleCalls_ReturnsIndependentCollections()
    {
        // Act
        var scoped1 = _provider.CreateScopedServices();
        var scoped2 = _provider.CreateScopedServices();

        // Assert
        Assert.NotSame(scoped1, scoped2);
    }

    [Fact]
    public void CreateScopedServices_EmptyRootServiceCollection_ReturnsEmptyCollection()
    {
        // Arrange
        var emptyServices = new ServiceCollection();
        var emptyProvider = emptyServices.BuildServiceProvider();
        var emptyPetraProvider = new PetraProvider(emptyProvider, emptyServices);

        // Act
        var scopedServices = emptyPetraProvider.CreateScopedServices();

        // Assert
        Assert.NotNull(scopedServices);
        Assert.Empty(scopedServices);
    }

    #endregion
}
