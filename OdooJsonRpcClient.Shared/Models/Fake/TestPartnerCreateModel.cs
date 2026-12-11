using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTable("test.partner")]
    public class TestPartnerCreateModel : IOdooCreateModel
    {
        [OdooProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type", NullValueHandling = NullValueHandling.Ignore)]
        public TestPartnerTypeOdooEnum? Type { get; set; }
    }
}
