using OSK.Petra.DependencyInjection.Attributes;

namespace OSK.Petra.DependencyInjection.UnitTests._Helpers;

public class ErrorInjectableObject
{
    [Inject]
    public TestInjectableObjectBase? TestService { get; set; }
}
