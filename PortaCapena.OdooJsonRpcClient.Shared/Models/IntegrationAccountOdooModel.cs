using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Account from the chart of accounts - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("account.account")]
    public class IntegrationAccountOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("code")]
        public string Code { get; set; }
    }
}
