using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// res.partner create model with library attributes only (no Newtonsoft) - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("res.partner")]
    public class IntegrationOdooPropertyPartnerCreateModel : IOdooCreateModel
    {
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("email")]
        public string Email { get; set; }

        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooIgnore]
        public string Note { get; set; }
    }
}
