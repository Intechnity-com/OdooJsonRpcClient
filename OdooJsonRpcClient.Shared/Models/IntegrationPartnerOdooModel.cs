using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small res.partner model without selection enums - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("res.partner")]
    public class IntegrationPartnerOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [JsonProperty("email")] // Newtonsoft attribute kept on purpose - backward compatibility
        public string Email { get; set; }

        [OdooProperty("active")]
        public bool Active { get; set; }

        [OdooProperty("is_company")]
        public bool IsCompany { get; set; }

        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooInclude(nameof(CountryId))]
        public IntegrationCountryOdooModel Country { get; set; }

        [OdooProperty("parent_id")]
        public long? ParentId { get; set; }

        [OdooProperty("category_id")]
        public long[] CategoryId { get; set; }

        [OdooProperty("write_date")]
        public System.DateTime? WriteDate { get; set; }

        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }
    }
}
