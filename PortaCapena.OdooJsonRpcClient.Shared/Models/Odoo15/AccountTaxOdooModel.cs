using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("account.tax")]
    public class AccountTaxOdooModel : IOdooModel
    {

        // required
        [OdooProperty("type_tax_use")]
        public TaxTypeAccountTaxOdooEnum TypeTaxUse { get; set; }

        [OdooProperty("tax_scope")]
        public TaxScopeAccountTaxOdooEnum? TaxScope { get; set; }

        // required
        [OdooProperty("amount_type")]
        public TaxComputationAccountTaxOdooEnum AmountType { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        // res.company
        // required
        [OdooProperty("company_id")]
        public long CompanyId { get; set; }

        // account.tax
        [OdooProperty("children_tax_ids")]
        public long[] ChildrenTaxIds { get; set; }

        // required
        [OdooProperty("sequence")]
        public int Sequence { get; set; }

        // required
        [OdooProperty("amount")]
        public double Amount { get; set; }

        [OdooProperty("price_include")]
        public bool? PriceInclude { get; set; }

        [OdooProperty("include_base_amount")]
        public bool? IncludeBaseAmount { get; set; }

        [OdooProperty("analytic")]
        public bool? Analytic { get; set; }

        // account.tax.group
        // required
        [OdooProperty("tax_group_id")]
        public long TaxGroupId { get; set; }

        [OdooProperty("hide_tax_exigibility")]
        public bool? HideTaxExigibility { get; set; }

        [OdooProperty("tax_exigibility")]
        public TaxDueAccountTaxOdooEnum? TaxExigibility { get; set; }

        // account.account
        [OdooProperty("cash_basis_transition_account_id")]
        public long? CashBasisTransitionAccountId { get; set; }

        // account.tax.repartition.line
        [OdooProperty("invoice_repartition_line_ids")]
        public long[] InvoiceRepartitionLineIds { get; set; }

        // account.tax.repartition.line
        [OdooProperty("refund_repartition_line_ids")]
        public long[] RefundRepartitionLineIds { get; set; }

        // res.country
        [OdooProperty("tax_fiscal_country_id")]
        public long? TaxFiscalCountryId { get; set; }

        [OdooProperty("country_code")]
        public string CountryCode { get; set; }

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("description")]
        public string Description { get; set; }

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


    // Determines where the tax is selectable. Note : 'None' means a tax can't be used by itself, however it can still be used in a group. 'adjustment' is used to perform tax adjustment.
    public enum TaxTypeAccountTaxOdooEnum
    {
        [EnumMember(Value = "sale")]
        Sales = 1,

        [EnumMember(Value = "purchase")]
        Purchases = 2,

        [EnumMember(Value = "none")]
        None = 3,
    }


    // Restrict the use of taxes to a type of product.
    public enum TaxScopeAccountTaxOdooEnum
    {
        [EnumMember(Value = "service")]
        Services = 1,

        [EnumMember(Value = "consu")]
        Goods = 2,
    }


    // 
    //     - Group of Taxes: The tax is a set of sub taxes.
    //     - Fixed: The tax amount stays the same whatever the price.
    //     - Percentage of Price: The tax amount is a % of the price:
    //         e.g 100 * (1 + 10%) = 110 (not price included)
    //         e.g 110 / (1 + 10%) = 100 (price included)
    //     - Percentage of Price Tax Included: The tax amount is a division of the price:
    //         e.g 180 / (1 - 10%) = 200 (not price included)
    //         e.g 200 * (1 - 10%) = 180 (price included)
    //         
    public enum TaxComputationAccountTaxOdooEnum
    {
        [EnumMember(Value = "group")]
        GroupOfTaxes = 1,

        [EnumMember(Value = "fixed")]
        Fixed = 2,

        [EnumMember(Value = "percent")]
        PercentageOfPrice = 3,

        [EnumMember(Value = "division")]
        PercentageOfPriceTaxIncluded = 4,
    }


    // Based on Invoice: the tax is due as soon as the invoice is validated.
    // Based on Payment: the tax is due as soon as the payment of the invoice is received.
    public enum TaxDueAccountTaxOdooEnum
    {
        [EnumMember(Value = "on_invoice")]
        BasedOnInvoice = 1,

        [EnumMember(Value = "on_payment")]
        BasedOnPayment = 2,
    }

}