using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small sale.order model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("sale.order")]
    public class IntegrationSaleOrderOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("state")]
        public string State { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooProperty("pricelist_id")]
        public long? PricelistId { get; set; }

        [OdooProperty("order_line")]
        public long[] OrderLineIds { get; set; }

        [OdooProperty("invoice_ids")]
        public long[] InvoiceIds { get; set; }

        [OdooProperty("picking_ids")]
        public long[] PickingIds { get; set; }

        [OdooProperty("amount_total")]
        public decimal AmountTotal { get; set; }
    }
}
