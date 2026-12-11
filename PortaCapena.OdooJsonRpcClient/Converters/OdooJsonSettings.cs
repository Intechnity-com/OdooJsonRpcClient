using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using PortaCapena.OdooJsonRpcClient.Consts;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Newtonsoft settings of requests and responses (JSON-RPC and JSON API), with support of models using <c>[OdooProperty]</c>.
    /// </summary>
    internal static class OdooJsonSettings
    {
        public static readonly JsonSerializerSettings Request = new JsonSerializerSettings
        {
            ContractResolver = new OdooContractResolver(),
            Converters = { new IsoDateTimeConverter { DateTimeFormat = OdooConsts.DateTimeFormat }, new OdooEnumConverter() }
        };

        public static readonly JsonSerializerSettings Response = new JsonSerializerSettings
        {
            // [OdooProperty] names also in plain result classes, e.g. ActionAsync<WindowAction>
            ContractResolver = new OdooContractResolver(),
            Converters = { new OdooAttributeModelConverter() }
        };
    }
}
