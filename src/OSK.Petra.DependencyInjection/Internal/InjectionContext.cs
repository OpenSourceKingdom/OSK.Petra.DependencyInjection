using OSK.Expressions.Invoker.Ports;

namespace OSK.Petra.DependencyInjection.Internal;

internal class InjectionContext(IInvoker invoker, bool isRequired)
{
    public IInvoker Invoker => invoker;

    public bool IsRequired => isRequired;
}
