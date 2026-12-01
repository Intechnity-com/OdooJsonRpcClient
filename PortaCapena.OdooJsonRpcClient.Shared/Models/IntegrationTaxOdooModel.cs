using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Converters;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small account.tax model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("account.tax")]
    [JsonConverter(typeof(OdooModelConverter))]
    public class IntegrationTaxOdooModel : IOdooModel
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type_tax_use")]
        public string TypeTaxUse { get; set; }

        [JsonProperty("company_id")]
        public long? CompanyId { get; set; }
    }
}
