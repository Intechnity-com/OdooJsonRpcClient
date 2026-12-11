using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("account.move.line")]
    public class AccountMoveLineOdooModel : IOdooModel
    {

        // account.move
        // required
        [OdooProperty("move_id")]
        public long MoveId { get; set; }

        [OdooProperty("move_name")]
        public string MoveName { get; set; }

        [OdooProperty("date")]
        public DateTime? Date { get; set; }

        [OdooProperty("ref")]
        public string Ref { get; set; }

        [OdooProperty("parent_state")]
        public StatusAccountMoveLineOdooEnum? ParentState { get; set; }

        // account.journal
        [OdooProperty("journal_id")]
        public long? JournalId { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        // res.currency
        [OdooProperty("company_currency_id")]
        public long? CompanyCurrencyId { get; set; }

        // res.country
        [OdooProperty("tax_fiscal_country_id")]
        public long? TaxFiscalCountryId { get; set; }

        // account.account
        [OdooProperty("account_id")]
        public long? AccountId { get; set; }

        [OdooProperty("account_internal_type")]
        public InternalTypeAccountMoveLineOdooEnum? AccountInternalType { get; set; }

        [OdooProperty("account_internal_group")]
        public InternalGroupAccountMoveLineOdooEnum? AccountInternalGroup { get; set; }

        // account.root
        [OdooProperty("account_root_id")]
        public long? AccountRootId { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("quantity")]
        public double? Quantity { get; set; }

        [OdooProperty("price_unit")]
        public double? PriceUnit { get; set; }

        [OdooProperty("discount")]
        public double? Discount { get; set; }

        [OdooProperty("debit")]
        public decimal? Debit { get; set; }

        [OdooProperty("credit")]
        public decimal? Credit { get; set; }

        [OdooProperty("balance")]
        public decimal? Balance { get; set; }

        [OdooProperty("cumulated_balance")]
        public decimal? CumulatedBalance { get; set; }

        [OdooProperty("amount_currency")]
        public decimal? AmountCurrency { get; set; }

        [OdooProperty("price_subtotal")]
        public decimal? PriceSubtotal { get; set; }

        [OdooProperty("price_total")]
        public decimal? PriceTotal { get; set; }

        [OdooProperty("reconciled")]
        public bool? Reconciled { get; set; }

        [OdooProperty("blocked")]
        public bool? Blocked { get; set; }

        [OdooProperty("date_maturity")]
        public DateTime? DateMaturity { get; set; }

        // res.currency
        // required
        [OdooProperty("currency_id")]
        public long CurrencyId { get; set; }

        // res.partner
        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        // uom.uom
        [OdooProperty("product_uom_id")]
        public long? ProductUomId { get; set; }

        // product.product
        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        // uom.category
        [OdooProperty("product_uom_category_id")]
        public long? ProductUomCategoryId { get; set; }

        // account.reconcile.model
        [OdooProperty("reconcile_model_id")]
        public long? ReconcileModelId { get; set; }

        // account.payment
        [OdooProperty("payment_id")]
        public long? PaymentId { get; set; }

        // account.bank.statement.line
        [OdooProperty("statement_line_id")]
        public long? StatementLineId { get; set; }

        // account.bank.statement
        [OdooProperty("statement_id")]
        public long? StatementId { get; set; }

        // account.tax
        [OdooProperty("tax_ids")]
        public long[] TaxIds { get; set; }

        // account.tax
        [OdooProperty("tax_line_id")]
        public long? TaxLineId { get; set; }

        // account.tax.group
        [OdooProperty("tax_group_id")]
        public long? TaxGroupId { get; set; }

        [OdooProperty("tax_base_amount")]
        public decimal? TaxBaseAmount { get; set; }

        [OdooProperty("tax_exigible")]
        public bool? TaxExigible { get; set; }

        // account.tax.repartition.line
        [OdooProperty("tax_repartition_line_id")]
        public long? TaxRepartitionLineId { get; set; }

        // account.account.tag
        [OdooProperty("tax_tag_ids")]
        public long[] TaxTagIds { get; set; }

        [OdooProperty("tax_audit")]
        public string TaxAudit { get; set; }

        [OdooProperty("amount_residual")]
        public decimal? AmountResidual { get; set; }

        [OdooProperty("amount_residual_currency")]
        public decimal? AmountResidualCurrency { get; set; }

        // account.full.reconcile
        [OdooProperty("full_reconcile_id")]
        public long? FullReconcileId { get; set; }

        // account.partial.reconcile
        [OdooProperty("matched_debit_ids")]
        public long[] MatchedDebitIds { get; set; }

        // account.partial.reconcile
        [OdooProperty("matched_credit_ids")]
        public long[] MatchedCreditIds { get; set; }

        [OdooProperty("matching_number")]
        public string MatchingNumber { get; set; }

        // account.analytic.line
        [OdooProperty("analytic_line_ids")]
        public long[] AnalyticLineIds { get; set; }

        // account.analytic.account
        [OdooProperty("analytic_account_id")]
        public long? AnalyticAccountId { get; set; }

        // account.analytic.tag
        [OdooProperty("analytic_tag_ids")]
        public long[] AnalyticTagIds { get; set; }

        [OdooProperty("recompute_tax_line")]
        public bool? RecomputeTaxLine { get; set; }

        [OdooProperty("display_type")]
        public DisplayTypeAccountMoveLineOdooEnum? DisplayType { get; set; }

        [OdooProperty("is_rounding_line")]
        public bool? IsRoundingLine { get; set; }

        [OdooProperty("exclude_from_invoice_tab")]
        public bool? ExcludeFromInvoiceTab { get; set; }

        // ir.attachment
        [OdooProperty("move_attachment_ids")]
        public long[] MoveAttachmentIds { get; set; }

        // purchase.order.line
        [OdooProperty("purchase_line_id")]
        public long? PurchaseLineId { get; set; }

        // purchase.order
        [OdooProperty("purchase_order_id")]
        public long? PurchaseOrderId { get; set; }

        [OdooProperty("predict_from_name")]
        public bool? PredictFromName { get; set; }

        [OdooProperty("expected_pay_date")]
        public DateTime? ExpectedPayDate { get; set; }

        [OdooProperty("internal_note")]
        public string InternalNote { get; set; }

        [OdooProperty("next_action_date")]
        public DateTime? NextActionDate { get; set; }

        // sale.order.line
        [OdooProperty("sale_line_ids")]
        public long[] SaleLineIds { get; set; }

        // account.asset
        [OdooProperty("asset_ids")]
        public long[] AssetIds { get; set; }

        // account_followup.followup.line
        [OdooProperty("followup_line_id")]
        public long? FollowupLineId { get; set; }

        [OdooProperty("followup_date")]
        public DateTime? FollowupDate { get; set; }

        // sale.subscription
        [OdooProperty("subscription_id")]
        public long? SubscriptionId { get; set; }

        [OdooProperty("subscription_start_date")]
        public DateTime? SubscriptionStartDate { get; set; }

        [OdooProperty("subscription_end_date")]
        public DateTime? SubscriptionEndDate { get; set; }

        [OdooProperty("subscription_mrr")]
        public decimal? SubscriptionMrr { get; set; }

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


    public enum StatusAccountMoveLineOdooEnum
    {
        [EnumMember(Value = "draft")]
        Draft = 1,

        [EnumMember(Value = "posted")]
        Posted = 2,

        [EnumMember(Value = "cancel")]
        Cancelled = 3,
    }


    // The 'Internal Type' is used for features available on different types of accounts: liquidity type is for cash or bank accounts, payable/receivable is for vendor/customer accounts.
    public enum InternalTypeAccountMoveLineOdooEnum
    {
        [EnumMember(Value = "other")]
        Regular = 1,

        [EnumMember(Value = "receivable")]
        Receivable = 2,

        [EnumMember(Value = "payable")]
        Payable = 3,

        [EnumMember(Value = "liquidity")]
        Liquidity = 4,
    }


    // The 'Internal Group' is used to filter accounts based on the internal group set on the account type.
    public enum InternalGroupAccountMoveLineOdooEnum
    {
        [EnumMember(Value = "equity")]
        Equity = 1,

        [EnumMember(Value = "asset")]
        Asset = 2,

        [EnumMember(Value = "liability")]
        Liability = 3,

        [EnumMember(Value = "income")]
        Income = 4,

        [EnumMember(Value = "expense")]
        Expense = 5,

        [EnumMember(Value = "off_balance")]
        OffBalance = 6,
    }


    // Technical field for UX purpose.
    public enum DisplayTypeAccountMoveLineOdooEnum
    {
        [EnumMember(Value = "line_section")]
        Section = 1,

        [EnumMember(Value = "line_note")]
        Note = 2,
    }

}