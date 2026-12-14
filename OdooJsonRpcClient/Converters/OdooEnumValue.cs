using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using OdooJsonRpcClient.Attributes;

namespace OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Odoo keys of selection enums, from <see cref="OdooEnumAttribute"/> or <see cref="EnumMemberAttribute"/>.
    /// </summary>
    internal static class OdooEnumValue
    {
        /// <summary>Odoo key of the enum member, or null when it has no attribute.</summary>
        public static string Find(FieldInfo field)
        {
            var odooEnum = field.GetCustomAttribute<OdooEnumAttribute>();
            if (odooEnum != null)
                return odooEnum.Value;

            return field.GetCustomAttribute<EnumMemberAttribute>()?.Value;
        }

        /// <summary>True when any member of the enum has an Odoo key.</summary>
        public static bool IsOdooEnum(Type enumType)
        {
            return enumType.IsEnum && enumType.GetFields(BindingFlags.Public | BindingFlags.Static).Any(x => Find(x) != null);
        }
    }
}
