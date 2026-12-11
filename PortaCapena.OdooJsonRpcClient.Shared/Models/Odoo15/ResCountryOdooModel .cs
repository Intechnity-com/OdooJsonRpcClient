using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("res.country")]
    public class ResCountryOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("code")]
        public string Code { get; set; }

        [OdooProperty("address_format")]
        public string AddressFormat { get; set; }

        // ir.ui.view
        [OdooProperty("address_view_id")]
        public long? AddressViewId { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        [OdooProperty("image_url")]
        public string ImageUrl { get; set; }

        [OdooProperty("phone_code")]
        public int? PhoneCode { get; set; }

        // res.country.group
        [OdooProperty("country_group_ids")]
        public long[] CountryGroupIds { get; set; }

        // res.country.state
        [OdooProperty("state_ids")]
        public long[] StateIds { get; set; }

        [OdooProperty("name_position")]
        public CustomerNamePositionResCountryOdooEnum? NamePosition { get; set; }

        [OdooProperty("vat_label")]
        public string VatLabel { get; set; }

        [OdooProperty("state_required")]
        public bool? StateRequired { get; set; }

        [OdooProperty("zip_required")]
        public bool? ZipRequired { get; set; }

        // required
        [OdooProperty("street_format")]
        public string StreetFormat { get; set; }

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

        [OdooProperty("x_studio_is_in_eu")]
        public bool? XStudioIsInEu { get; set; }
    }


    // Determines where the customer/company name should be placed, i.e. after or before the address.
    public enum CustomerNamePositionResCountryOdooEnum
    {
        [EnumMember(Value = "before")]
        BeforeAddress = 1,

        [EnumMember(Value = "after")]
        AfterAddress = 2,
    }
}