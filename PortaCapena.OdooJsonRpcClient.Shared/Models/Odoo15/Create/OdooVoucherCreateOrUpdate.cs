using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15.Create
{
    [OdooTableName("coupon.program")]
    public class OdooVoucherCreateOrUpdate : IOdooCreateModel
    {
        [OdooProperty("name")]
        public string Name { get; set; }
        [OdooProperty("active")]
        public bool Active { get; set; }
        [OdooProperty("promo_code")]
        public string PromoCode { get; set; }
        [OdooProperty("rule_date_to")]
        public DateTime? RuleDateTo { get; set; }
        [OdooProperty("program_type")]
        public string ProgramType { get; set; }
        [OdooProperty("discount_fixed_amount")]
        public double DiscountFixedAmount { get; set; }
        [OdooProperty("discount_type")]
        public string DiscountType { get; set; }
    }
}