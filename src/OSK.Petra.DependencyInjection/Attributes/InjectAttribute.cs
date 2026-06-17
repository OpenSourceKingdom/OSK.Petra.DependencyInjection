using System;

namespace OSK.Petra.DependencyInjection.Attributes;

/// <summary>
/// An attribute that works with the Petra dependency injection system and is used to inform the dependency injector of what properties should receive values
/// </summary>
[AttributeUsage(validOn: AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class InjectAttribute : Attribute
{
    #region Variables

    /// <summary>
    /// Determines if the injection of the property is required or can be null
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item> Setting this value to true will cause an exception to be thrown if the service is not added to the dependency container </item>
    /// </list>
    /// </remarks>
    public bool IsRequired { get; set; }

    #endregion
}
