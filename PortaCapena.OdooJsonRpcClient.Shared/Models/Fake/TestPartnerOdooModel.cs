using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Converters;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTable("test.partner")]
    [JsonConverter(typeof(OdooModelConverter))] // Newtonsoft attribute kept on purpose - backward compatibility, also used by JsonConvert in mapping tests
    public class TestPartnerOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("is_company")]
        public bool IsCompany { get; set; }

        [OdooProperty("credit_limit")]
        public double? CreditLimit { get; set; }

        [OdooProperty("balance")]
        public decimal? Balance { get; set; }

        [JsonProperty("color")] // Newtonsoft attribute kept on purpose - backward compatibility
        public int? Color { get; set; }

        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooInclude(nameof(CountryId))]
        public TestCountryOdooModel Country { get; set; }

        [OdooProperty("parent_id")]
        public long? ParentId { get; set; }

        [OdooProperty("category_id")]
        public long[] CategoryId { get; set; }

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        [OdooProperty("type")]
        public TestPartnerTypeOdooEnum? Type { get; set; }

        [OdooProperty("properties")]
        public string Properties { get; set; }

        [OdooProperty("raw")]
        public object Raw { get; set; }

        [OdooProperty("analytic_distribution")]
        public Dictionary<string, double> AnalyticDistribution { get; set; }

        [JsonIgnore]
        public string Computed => Name?.ToUpperInvariant();
    }
}
