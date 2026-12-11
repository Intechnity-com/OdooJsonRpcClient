using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTableName("test.order.line")]
    public class TestOrderLineOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("country_id")]
        public long CountryId { get; set; }

        [OdooInclude(nameof(CountryId))]
        public TestCountryOdooModel Country { get; set; }

        [OdooProperty("tag_ids")]
        public long[] TagIds { get; set; }

        [OdooInclude(nameof(TagIds))]
        public TestCountryOdooModel[] Tags { get; set; }
    }
}
