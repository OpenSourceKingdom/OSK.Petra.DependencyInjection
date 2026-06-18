using OSK.Petra.DependencyInjection.Attributes;

namespace OSK.Petra.DependencyInjection.UnitTests._Helpers;

public class TestInjectableObjectBase
{
    public IServiceProvider? NotInjectedProvider { get; set; }

    [Inject]
    public IServiceProvider? InjectedProvider { get; set; }

    [Inject]
    private IFakeService? _privateInjectableService;

    [Inject]
    internal ITestService? InternalInjectableService { get; set; }

    [Inject]
    protected IServiceProvider? ProtectedServiceProvider { get; set; }

    public IServiceProvider? GetProtectedServiceProvider() => ProtectedServiceProvider;
    public IFakeService? GetPrivateInjectableService() => _privateInjectableService;
}
