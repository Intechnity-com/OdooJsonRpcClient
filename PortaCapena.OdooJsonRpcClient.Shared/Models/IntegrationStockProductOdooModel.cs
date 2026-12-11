using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small product.product model for stock - works with Odoo 15 and 19 in integration tests (is_storable only in Odoo 18+).
    /// </summary>
    [OdooTableName("product.product")]
    public class IntegrationStockProductOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("default_code")]
        public string DefaultCode { get; set; }

        [OdooProperty("type")]
        public string Type { get; set; }

        [OdooProperty("is_storable")]
        public bool? IsStorable { get; set; }

        [OdooProperty("qty_available")]
        public double? QtyAvailable { get; set; }
    }
}
