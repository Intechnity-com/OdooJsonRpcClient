using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small product.template model without selection enums - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("product.template")]
    public class IntegrationProductOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("list_price")]
        public double ListPrice { get; set; }

        [OdooProperty("categ_id")]
        public long CategId { get; set; }
    }
}
