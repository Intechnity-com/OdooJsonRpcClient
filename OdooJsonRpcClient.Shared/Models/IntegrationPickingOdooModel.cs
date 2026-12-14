using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small stock.picking model (delivery / receipt) - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("stock.picking")]
    public class IntegrationPickingOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("state")]
        public string State { get; set; }

        [OdooProperty("origin")]
        public string Origin { get; set; }

        [OdooProperty("picking_type_code")]
        public string PickingTypeCode { get; set; }
    }
}
