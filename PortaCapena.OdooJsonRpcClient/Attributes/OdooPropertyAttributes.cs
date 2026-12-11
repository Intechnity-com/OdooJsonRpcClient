using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;

namespace PortaCapena.OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Odoo field attributes of model properties: <see cref="OdooPropertyAttribute"/> / <see cref="OdooIgnoreAttribute"/>,
    /// or Newtonsoft <c>[JsonProperty]</c> / <c>[JsonIgnore]</c> of older models.
    /// </summary>
    internal static class OdooPropertyAttributes
    {
        private static readonly ConcurrentDictionary<Type, bool> UsesOdooPropertyCache = new ConcurrentDictionary<Type, bool>();

        /// <summary>Odoo field name of the property, or null when it has no <see cref="OdooPropertyAttribute"/> nor <c>[JsonProperty]</c>.</summary>
        public static string GetName(PropertyInfo property)
        {
            return property.GetCustomAttribute<OdooPropertyAttribute>()?.Name
                ?? property.GetCustomAttribute<JsonPropertyAttribute>()?.PropertyName;
        }

        /// <summary>Property is not an Odoo field (<see cref="OdooIgnoreAttribute"/>, <c>[JsonIgnore]</c> or <see cref="OdooIncludeAttribute"/>).</summary>
        public static bool IsIgnored(PropertyInfo property)
        {
            return property.IsDefined(typeof(OdooIgnoreAttribute))
                || property.IsDefined(typeof(JsonIgnoreAttribute))
                || property.IsDefined(typeof(OdooIncludeAttribute));
        }

        /// <summary>Model uses <see cref="OdooPropertyAttribute"/> (does not need Newtonsoft attributes).</summary>
        public static bool UsesOdooProperty(Type type)
        {
            return UsesOdooPropertyCache.GetOrAdd(type, t =>
                t.GetProperties(BindingFlags.Public | BindingFlags.Instance).Any(x => x.IsDefined(typeof(OdooPropertyAttribute))));
        }
    }
}
