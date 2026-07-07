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

    #region GetService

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

    #region GetServiceDescriptors

    [Fact]
    public void GetServiceDescriptors_ReturnsServiceDescriptors()
    {
        // Arrange/Act
        var descriptors = _provider.GetServiceDescriptors();

        // Assert
        Assert.Equal(_rootServices, descriptors);
    }

    #endregion
}
