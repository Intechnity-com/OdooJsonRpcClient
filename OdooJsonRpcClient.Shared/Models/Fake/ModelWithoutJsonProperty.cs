using Newtonsoft.Json;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Fake
{
    [JsonConverter(typeof(OdooModelConverter))]
    public class ModelWithoutJsonProperty : IOdooModel
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        public string NotMapped { get; set; }
    }
}
