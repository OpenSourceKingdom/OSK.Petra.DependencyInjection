namespace OSK.Petra.DependencyInjection.UnitTests._Helpers;

public class TestNonInjectableObject
{
    public IServiceProvider? ServiceProvider { get; set; }

    public IFakeService? FakeService { get; set; }

    public ITestService? TestService { get; set; }
}
