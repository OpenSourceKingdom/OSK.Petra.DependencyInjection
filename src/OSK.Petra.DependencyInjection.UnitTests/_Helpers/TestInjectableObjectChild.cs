using OSK.Petra.DependencyInjection.Attributes;

namespace OSK.Petra.DependencyInjection.UnitTests._Helpers;

public class TestInjectableObjectChild: TestInjectableObjectBase
{
    [Inject]
    public IServiceProvider? ChildServices { get; set; }

    [Inject(NotRequired = true)]
    public TestInjectableObjectBase? UnregisteredInjected { get; set; }
}
