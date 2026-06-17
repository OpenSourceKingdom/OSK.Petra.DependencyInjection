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
    /// Determines if the injection of the property is not required and can be null
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item> Setting this value to true will cause the dependency to be null if it is not added to the dependency system</item>
    /// </list>
    /// </remarks>
    public bool NotRequired { get; set; }

    #endregion
}
