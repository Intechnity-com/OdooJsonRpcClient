using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("product.pricelist")]
    public class ProductPriceListOdooDto : IOdooModel
    {

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        // product.pricelist.item
        [OdooProperty("item_ids")]
        public long[] ItemIds { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long CurrencyId { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        // res.country.group
        [OdooProperty("country_group_ids")]
        public long[] CountryGroupIds { get; set; }

        [OdooProperty("discount_policy")]
        public string DiscountPolicy { get; set; }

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

}