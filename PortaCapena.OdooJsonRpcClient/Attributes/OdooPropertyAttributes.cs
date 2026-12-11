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

        /// <summary>
        /// Foreign key property of a navigation property with <see cref="OdooIncludeAttribute"/>, e.g. <c>PartnerId</c> of <c>Partner</c>.
        /// Throws when the navigation has no attribute or the foreign key property is not found.
        /// </summary>
        public static PropertyInfo GetForeignKey(PropertyInfo navigation)
        {
            var attribute = navigation.GetCustomAttribute<OdooIncludeAttribute>()
                ?? throw new ArgumentException($"Property '{navigation.DeclaringType.Name}.{navigation.Name}' has no [{nameof(OdooIncludeAttribute)}] attribute with the foreign key property name, e.g. [OdooInclude(nameof(PartnerId))]");

            return navigation.DeclaringType.GetProperty(attribute.ForeignKeyPropertyName, BindingFlags.Public | BindingFlags.Instance)
                ?? throw new ArgumentException($"Foreign key property '{attribute.ForeignKeyPropertyName}' of include '{navigation.DeclaringType.Name}.{navigation.Name}' not found");
        }

        /// <summary>Odoo field name of the property; throws when it has no <see cref="OdooPropertyAttribute"/> nor <c>[JsonProperty]</c>.</summary>
        public static string GetRequiredName(PropertyInfo property)
        {
            return GetName(property)
                ?? throw new ArgumentException($"Property '{property.DeclaringType.Name}.{property.Name}' has no [OdooProperty] / [JsonProperty] attribute with odoo field name");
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
