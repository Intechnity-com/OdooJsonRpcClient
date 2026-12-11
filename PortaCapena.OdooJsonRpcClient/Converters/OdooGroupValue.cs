using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Converts a value of a <c>read_group</c> group: many2one key <c>[id, name]</c> gives the id,
    /// <c>false</c> / <c>null</c> (empty group or no records) gives the default value.
    /// </summary>
    internal static class OdooGroupValue
    {
        public static T Convert<T>(object value)
        {
            if (value == null)
                return default;

            var token = value as JToken ?? JToken.FromObject(value);
            if (token is JArray array)
                token = array.Count > 0 ? array[0] : JValue.CreateNull();

            if (token.Type == JTokenType.Null || (token.Type == JTokenType.Boolean && !token.Value<bool>() && typeof(T) != typeof(bool) && typeof(T) != typeof(bool?)))
                return default;

            return token.ToObject<T>(JsonSerializer.CreateDefault(OdooJsonSettings.Response));
        }
    }
}
