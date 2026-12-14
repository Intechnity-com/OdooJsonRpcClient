using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small purchase.order model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("purchase.order")]
    public class IntegrationPurchaseOrderOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("state")]
        public string State { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooProperty("order_line")]
        public long[] OrderLineIds { get; set; }

        [OdooProperty("picking_ids")]
        public long[] PickingIds { get; set; }
    }
}
