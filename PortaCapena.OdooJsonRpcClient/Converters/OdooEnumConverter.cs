using System;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Sends selection enums (members with <c>[EnumMember(Value = "...")]</c>) as Odoo keys,
    /// so they need no <c>[JsonConverter(typeof(StringEnumConverter))]</c>. Enums with own converter are not changed.
    /// </summary>
    internal sealed class OdooEnumConverter : StringEnumConverter
    {
        public override bool CanConvert(Type objectType)
        {
            var enumType = Nullable.GetUnderlyingType(objectType) ?? objectType;
            return enumType.IsEnum
                && !enumType.IsDefined(typeof(JsonConverterAttribute))
                && enumType.GetFields(BindingFlags.Public | BindingFlags.Static).Any(x => x.IsDefined(typeof(EnumMemberAttribute)));
        }
    }
}
