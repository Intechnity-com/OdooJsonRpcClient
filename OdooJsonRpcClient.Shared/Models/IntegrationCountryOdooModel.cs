using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small res.country model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("res.country")]
    public class IntegrationCountryOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("code")]
        public string Code { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }
    }
}
