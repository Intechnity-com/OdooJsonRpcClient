using System.Linq;
using Newtonsoft.Json.Linq;
using PortaCapena.OdooJsonRpcClient.Result;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Turns Newtonsoft <see cref="JToken"/> into plain .NET values, so results read as <c>object</c>
    /// (e.g. <c>ActionAsync&lt;object&gt;</c>) need no Newtonsoft: object - <c>Dictionary&lt;string, object&gt;</c>,
    /// array - <c>List&lt;object&gt;</c>, other values - <c>bool</c>, <c>long</c>, <c>double</c>, <c>string</c> or null.
    /// </summary>
    internal static class OdooPlainValue
    {
        public static object From(JToken token)
        {
            switch (token)
            {
                case JObject obj:
                    return obj.Properties().ToDictionary(x => x.Name, x => From(x.Value));
                case JArray array:
                    return array.Select(From).ToList();
                case JValue value:
                    return value.Value;
                default:
                    return token;
            }
        }

        /// <summary>Converts the value of an <c>OdooResult&lt;object&gt;</c>; results of other types are returned unchanged.</summary>
        public static OdooResult<T> Convert<T>(OdooResult<T> result)
        {
            if (typeof(T) == typeof(object) && result != null && result.Value is JToken token)
                result.Value = (T)From(token);
            return result;
        }
    }
}
