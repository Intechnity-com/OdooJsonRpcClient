using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTable("test.other")]
    public class TableModelWithoutJsonProperty : IOdooModel
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        public string NotMapped { get; set; }
    }
}
