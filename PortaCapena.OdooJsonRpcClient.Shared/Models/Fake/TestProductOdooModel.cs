using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    /// <summary>
    /// Model with library attributes only - no Newtonsoft attributes nor usings.
    /// </summary>
    [OdooTableName("test.product")]
    public class TestProductOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("type")]
        public TestProductTypeOdooEnum? Type { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooInclude(nameof(PartnerId))]
        public TestPartnerOdooModel Partner { get; set; }

        [OdooProperty("tag_ids")]
        public long[] TagIds { get; set; }

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        [OdooIgnore]
        public string Note { get; set; }
    }
}
