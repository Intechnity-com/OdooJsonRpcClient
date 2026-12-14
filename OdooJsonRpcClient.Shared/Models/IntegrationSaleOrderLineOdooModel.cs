using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small sale.order.line model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("sale.order.line")]
    public class IntegrationSaleOrderLineOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("order_id")]
        public long? OrderId { get; set; }

        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        [OdooProperty("product_uom_qty")]
        public double? Quantity { get; set; }

        [OdooProperty("price_unit")]
        public decimal? PriceUnit { get; set; }

        [OdooProperty("qty_delivered")]
        public double? QtyDelivered { get; set; }
    }
}
