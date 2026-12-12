using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Fake
{
    // Obsolete attribute kept on purpose - backward compatibility
#pragma warning disable CS0618
    [OdooTableName("test.currency")]
#pragma warning restore CS0618
    [JsonConverter(typeof(OdooModelConverter))]
    public class TestCurrencyOdooModel : IOdooModel
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
