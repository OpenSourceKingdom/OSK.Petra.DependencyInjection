using Microsoft.Extensions.DependencyInjection;
using OSK.Expressions.Invoker;
using OSK.Petra.DependencyInjection.Attributes;
using OSK.Petra.DependencyInjection.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace OSK.Petra.DependencyInjection;

/// <summary>
/// A service dependency injector that utilizes the <see cref="InjectAttribute"/> to determine what services to inject into an object.
/// </summary>
public static class DependencyInjector
{
    #region Variables

    private static readonly Dictionary<Type, InjectionContext[]> _injectionContexts = [];

    #endregion

    #region IDependencyInjector

    /// <summary>
    /// Injects the needed dependenceies into the <typeparamref name="TValue"/> object, using the provided <see cref="IServiceProvider"/>
    /// </summary>
    /// <typeparam name="TValue">The object type being injected</typeparam>
    /// <param name="serviceProvider">The service provider to use for the injection</param>
    /// <param name="target">The object being injected into</param>
    /// <exception cref="ArgumentNullException">Thrown if either service provider or target paramters are null</exception>
    public static void InjectDependencies<TValue>(IServiceProvider serviceProvider, TValue target)
        where TValue : class
    {
        if (serviceProvider is null)
        {
            throw new ArgumentNullException(nameof(serviceProvider));
        }
        if (target is null)
        {
            throw new ArgumentNullException(nameof(target));
        }

        var objectType = target.GetType();
        if (!_injectionContexts.TryGetValue(objectType, out var injectionContexts))
        {
            injectionContexts = [.. GetInjectableMembers(objectType)
                .Select(memberInjectionData =>
                {
                    var invoker = InvokerFactory.CreateInvoker(memberInjectionData.Item1, memberInjectionData.Item2);
                    return new InjectionContext(invoker, !memberInjectionData.Item3.NotRequired);
                })];

            _injectionContexts[objectType] = injectionContexts;
        }

        foreach (var injectionContext in injectionContexts)
        {
            var serviceType = injectionContext.Invoker.ParameterTypes.First();

            var injectionArgument = injectionContext.IsRequired
                ? serviceProvider.GetRequiredService(serviceType)
                : serviceProvider.GetService(serviceType);

            injectionContext.Invoker.FastInvoke(target, [injectionArgument]);
        }
    }

    #endregion

    #region Helpers

    private static IEnumerable<Tuple<Type, MemberInfo, InjectAttribute>> GetInjectableMembers(Type type)
    {
        var currentType = type;
        while (currentType != null && currentType != typeof(object))
        {
            // We use DeclaredOnly to avoid getting duplicates as we walk up the tree
            var members = currentType.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                                                 BindingFlags.DeclaredOnly)
                                     .Where(member => (member is PropertyInfo || member is FieldInfo) 
                                            && member.GetCustomAttribute<InjectAttribute>() is not null);
            foreach (var member in members)
            {
                yield return new Tuple<Type, MemberInfo, InjectAttribute>(currentType, member, member.GetCustomAttribute<InjectAttribute>());
            }

            currentType = currentType.BaseType;
        }
    }

    #endregion
}
