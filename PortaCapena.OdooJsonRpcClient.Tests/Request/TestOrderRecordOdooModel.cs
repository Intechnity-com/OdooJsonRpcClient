using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Shared.Models.Fake;

namespace PortaCapena.OdooJsonRpcClient.Tests.Request
{
    /// <summary>
    /// Model declared as C# record with init-only properties.
    /// </summary>
    [OdooTable("test.order")]
    public record TestOrderRecordOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; init; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; init; }

        [OdooInclude(nameof(PartnerId))]
        public TestPartnerOdooModel Partner { get; init; }
    }
}
