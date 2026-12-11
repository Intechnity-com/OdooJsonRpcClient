using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Stock quantity of a product in a location - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("stock.quant")]
    public class IntegrationStockQuantOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        [OdooProperty("location_id")]
        public long? LocationId { get; set; }

        [OdooProperty("quantity")]
        public double? Quantity { get; set; }

        [OdooProperty("inventory_quantity")]
        public double? InventoryQuantity { get; set; }
    }
}
