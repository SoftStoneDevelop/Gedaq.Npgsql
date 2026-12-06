using System;
using System.Diagnostics;

namespace Gedaq.Npgsql.Attributes
{
    /// <summary>
    /// An attribute indicating that the parameters in a method are passed dynamically and are unknown at build time.
    /// </summary>
    /// <seealso href="https://github.com/SoftStoneDevelop/Gedaq.Npgsql/blob/main/Documentation/DynamicParametr.md"/>
    [Conditional("INCLUDE_GENERATOR_ATTRIBUTES")]
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class DynamicParametrAttribute : Attribute
    {
    }
}
