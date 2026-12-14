using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small product.product model with invoice policy - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("product.product")]
    public class IntegrationServiceProductOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("type")]
        public string Type { get; set; }

        [OdooProperty("invoice_policy")]
        public string InvoicePolicy { get; set; }

        [OdooProperty("list_price")]
        public decimal? ListPrice { get; set; }
    }
}
