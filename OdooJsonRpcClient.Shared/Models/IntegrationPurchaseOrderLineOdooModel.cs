using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small purchase.order.line model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("purchase.order.line")]
    public class IntegrationPurchaseOrderLineOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("order_id")]
        public long? OrderId { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        [OdooProperty("product_qty")]
        public double? Quantity { get; set; }

        [OdooProperty("price_unit")]
        public decimal? PriceUnit { get; set; }

        [OdooProperty("qty_received")]
        public double? QtyReceived { get; set; }
    }
}
