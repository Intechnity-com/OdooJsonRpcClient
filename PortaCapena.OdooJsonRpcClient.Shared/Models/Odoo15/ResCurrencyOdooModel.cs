using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("res.currency")]
    public class ResCurrencyOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        // required
        [OdooProperty("symbol")]
        public string Symbol { get; set; }

        [OdooProperty("rate")]
        public double? Rate { get; set; }

        // res.currency.rate
        [OdooProperty("rate_ids")]
        public long[] RateIds { get; set; }

        [OdooProperty("rounding")]
        public double? Rounding { get; set; }

        [OdooProperty("decimal_places")]
        public int? DecimalPlaces { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        [OdooProperty("position")]
        public SymbolPositionResCurrencyOdooEnum? Position { get; set; }

        [OdooProperty("date")]
        public DateTime? Date { get; set; }

        [OdooProperty("currency_unit_label")]
        public string CurrencyUnitLabel { get; set; }

        [OdooProperty("currency_subunit_label")]
        public string CurrencySubunitLabel { get; set; }

        [OdooProperty("display_rounding_warning")]
        public bool? DisplayRoundingWarning { get; set; }

        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("display_name")]
        public string DisplayName { get; set; }

        // res.users
        [OdooProperty("create_uid")]
        public long? CreateUid { get; set; }

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        // res.users
        [OdooProperty("write_uid")]
        public long? WriteUid { get; set; }

        [OdooProperty("write_date")]
        public DateTime? WriteDate { get; set; }

        [OdooProperty("__last_update")]
        public DateTime? LastUpdate { get; set; }
    }


    // Determines where the currency symbol should be placed after or before the amount.
    public enum SymbolPositionResCurrencyOdooEnum
    {
        [EnumMember(Value = "after")]
        AfterAmount = 1,

        [EnumMember(Value = "before")]
        BeforeAmount = 2,
    }

}