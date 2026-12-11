using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small account.tax model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("account.tax")]
    public class IntegrationTaxOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("type_tax_use")]
        public string TypeTaxUse { get; set; }

        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }
    }
}
