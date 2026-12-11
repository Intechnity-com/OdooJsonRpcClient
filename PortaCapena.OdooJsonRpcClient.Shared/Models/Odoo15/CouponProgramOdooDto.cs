using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("coupon.program")]
    public class CouponProgramOdooDto : IOdooModel
    {

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        // coupon.rule
        [OdooProperty("rule_id")]
        public long RuleId { get; set; }

        // coupon.reward
        [OdooProperty("reward_id")]
        public long RewardId { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        [OdooProperty("maximum_use_number")]
        public int? MaximumUseNumber { get; set; }

        [OdooProperty("program_type")]
        public string ProgramType { get; set; }

        [OdooProperty("promo_code_usage")]
        public string PromoCodeUsage { get; set; }

        [OdooProperty("promo_code")]
        public string PromoCode { get; set; }

        [OdooProperty("promo_applicability")]
        public string PromoApplicability { get; set; }

        // coupon.coupon
        [OdooProperty("coupon_ids")]
        public long[] CouponIds { get; set; }

        [OdooProperty("coupon_count")]
        public int? CouponCount { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        [OdooProperty("validity_duration")]
        public int? ValidityDuration { get; set; }

        [OdooProperty("order_count")]
        public int? OrderCount { get; set; }

        // website
        [OdooProperty("website_id")]
        public long? WebsiteId { get; set; }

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

        [OdooProperty("rule_date_from")]
        public DateTime? RuleDateFrom { get; set; }

        [OdooProperty("rule_date_to")]
        public DateTime? RuleDateTo { get; set; }

        [OdooProperty("rule_partners_domain")]
        public string RulePartnersDomain { get; set; }

        [OdooProperty("rule_products_domain")]
        public string RuleProductsDomain { get; set; }

        [OdooProperty("rule_min_quantity")]
        public int? RuleMinQuantity { get; set; }

        [OdooProperty("rule_minimum_amount")]
        public double? RuleMinimumAmount { get; set; }

        [OdooProperty("rule_minimum_amount_tax_inclusion")]
        public string RuleMinimumAmountTaxInclusion { get; set; }

        [OdooProperty("reward_description")]
        public string RewardDescription { get; set; }

        // product.product
        [OdooProperty("reward_product_id")]
        public long? RewardProductId { get; set; }

        [OdooProperty("reward_product_quantity")]
        public int? RewardProductQuantity { get; set; }

        [OdooProperty("discount_type")]
        public string DiscountType { get; set; }

        [OdooProperty("discount_percentage")]
        public double? DiscountPercentage { get; set; }

        [OdooProperty("discount_apply_on")]
        public string DiscountApplyOn { get; set; }

        // product.product
        [OdooProperty("discount_specific_product_ids")]
        public long[] DiscountSpecificProductIds { get; set; }

        [OdooProperty("discount_max_amount")]
        public double? DiscountMaxAmount { get; set; }

        [OdooProperty("discount_fixed_amount")]
        public double? DiscountFixedAmount { get; set; }

        // uom.uom
        [OdooProperty("reward_product_uom_id")]
        public long? RewardProductUomId { get; set; }

        // product.product
        [OdooProperty("discount_line_product_id")]
        public long? DiscountLineProductId { get; set; }

        [OdooProperty("reward_type")]
        public string RewardType { get; set; }
    }
}
