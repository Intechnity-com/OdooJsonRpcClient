using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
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
