using Microsoft.Extensions.DependencyInjection;
using OSK.Petra.DependencyInjection.UnitTests._Helpers;

namespace OSK.Petra.DependencyInjection.UnitTests;

public class DependencyInjectorTests
{
    #region Variables

    private readonly IServiceProvider _serviceProvider;
    private readonly ITestService _testService;
    private readonly IFakeService _fakeService;

    #endregion

    #region Constructors

    public DependencyInjectorTests()
    {
        _testService = new TestService();
        _fakeService = new FakeService();

        var collection = new ServiceCollection();
        collection.AddSingleton<ITestService>(_testService);
        collection.AddSingleton<IFakeService>(_fakeService);
        _serviceProvider = collection.BuildServiceProvider();
    }

    #endregion

    #region InjectDependencies_NullServiceProvider_ThrowsArgumentNullException

    [Fact]
    public void InjectDependencies_NullServiceProvider_ThrowsArgumentNullException()
    {
        // Arrange
        var target = new TestInjectableObjectBase();

        // Act/Assert
        Assert.Throws<ArgumentNullException>(() => DependencyInjector.InjectDependencies(null!, target));
    }

    [Fact]
    public void InjectDependencies_NullValue_ThrowsArgumentNullException()
    {
        // Arrange
        TestInjectableObjectBase? target = null;

        // Act/Assert
        Assert.Throws<ArgumentNullException>(() => DependencyInjector.InjectDependencies(_serviceProvider, target!));
    }

    [Fact]
    public void InjectDependencies_ValueRequiresServiceNotRegistered_ThrowsInvalidOperationException()
    {
        // Arrange
        var target = new ErrorInjectableObject();

        // Act/Assert
        Assert.Throws<InvalidOperationException>(() => DependencyInjector.InjectDependencies(_serviceProvider, target));
    }

    [Fact]
    public void InjectDependencies_BasicClass_HasVaryingPropertiesAndFields_ReturnsExpectedInjections()
    {
        // Arrange
        var target = new TestInjectableObjectBase();

        // Act
        DependencyInjector.InjectDependencies(_serviceProvider, target);

        // Assert
        Assert.NotNull(target.InjectedProvider);
        Assert.NotNull(target.InternalInjectableService);
        Assert.Null(target.NotInjectedProvider);

        Assert.NotNull(target.GetPrivateInjectableService());
        Assert.NotNull(target.GetProtectedServiceProvider());
    }

    [Fact]
    public void InjectDependencies_ChildClass_HasVaryingPropertiesAndFields_ReturnsExpectedInjections()
    {
        // Arrange
        var target = new TestInjectableObjectChild();

        // Act
        DependencyInjector.InjectDependencies(_serviceProvider, target);

        // Assert
        Assert.NotNull(target.InjectedProvider);
        Assert.NotNull(target.InternalInjectableService);
        Assert.Null(target.NotInjectedProvider);

        Assert.NotNull(target.GetPrivateInjectableService());
        Assert.NotNull(target.GetProtectedServiceProvider());

        Assert.NotNull(target.ChildServices);
        Assert.Null(target.UnregisteredInjected);
    }

    #endregion
}
