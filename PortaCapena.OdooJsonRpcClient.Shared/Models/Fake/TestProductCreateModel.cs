using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    /// <summary>
    /// Create model with library attributes only - no Newtonsoft attributes nor usings.
    /// </summary>
    [OdooTableName("test.product")]
    public class TestProductCreateModel : IOdooCreateModel
    {
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("type")]
        public TestProductTypeOdooEnum Type { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooProperty("description", IgnoreNull = true)]
        public string Description { get; set; }

        [OdooIgnore]
        public string Note { get; set; }
    }
}
