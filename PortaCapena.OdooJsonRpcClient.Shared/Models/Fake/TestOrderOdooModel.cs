using System.Collections.Generic;
using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTableName("test.order")]
    public class TestOrderOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [JsonProperty("name")] // Newtonsoft attribute kept on purpose - backward compatibility
        public string Name { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooInclude(nameof(PartnerId))]
        public TestPartnerOdooModel Partner { get; set; }

        [OdooProperty("line_ids")]
        public long[] LineIds { get; set; }

        [OdooInclude(nameof(LineIds))]
        public TestOrderLineOdooModel[] Lines { get; set; }

        [OdooProperty("tag_ids")]
        public long[] TagIds { get; set; }

        [OdooInclude(nameof(TagIds))]
        public List<TestCountryOdooModel> Tags { get; set; }
    }
}
