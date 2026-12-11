using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Sends model properties with <see cref="OdooPropertyAttribute"/> under their Odoo field names and skips
    /// <see cref="OdooIgnoreAttribute"/> / <see cref="OdooIncludeAttribute"/> properties (e.g. create / update models),
    /// and null values of properties with <see cref="OdooPropertyAttribute.IgnoreNull"/>.
    /// Properties with Newtonsoft attributes are serialized as before.
    /// </summary>
    internal sealed class OdooContractResolver : DefaultContractResolver
    {
        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            var property = base.CreateProperty(member, memberSerialization);

            var odooProperty = member.GetCustomAttribute<OdooPropertyAttribute>();
            if (odooProperty != null)
            {
                property.PropertyName = odooProperty.Name;
                if (odooProperty.IgnoreNull)
                    property.NullValueHandling = NullValueHandling.Ignore;
            }

            if (member.IsDefined(typeof(OdooIgnoreAttribute)) || member.IsDefined(typeof(OdooIncludeAttribute)))
                property.Ignored = true;

            return property;
        }
    }
}
