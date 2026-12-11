using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// res.partner model with library attributes only (no Newtonsoft) - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("res.partner")]
    public class IntegrationOdooPropertyPartnerModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("email")]
        public string Email { get; set; }

        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooInclude(nameof(CountryId))]
        public IntegrationCountryOdooModel Country { get; set; }

        [OdooIgnore]
        public string Note { get; set; }
    }
}
