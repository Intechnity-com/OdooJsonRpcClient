using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("sale.order")]
    public class SaleOrderOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("origin")]
        public string Origin { get; set; }

        [OdooProperty("client_order_ref")]
        public string ClientOrderRef { get; set; }

        [OdooProperty("reference")]
        public string Reference { get; set; }

        [OdooProperty("state")]
        public StatusOdooEnum? State { get; set; }

        // required
        [OdooProperty("date_order")]
        public DateTime DateOrder { get; set; }

        [OdooProperty("validity_date")]
        public DateTime? ValidityDate { get; set; }

        [OdooProperty("is_expired")]
        public bool? IsExpired { get; set; }

        [OdooProperty("require_signature")]
        public bool? RequireSignature { get; set; }

        [OdooProperty("require_payment")]
        public bool? RequirePayment { get; set; }

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        // res.users
        [OdooProperty("user_id")]
        public long? UserId { get; set; }

        // res.partner
        // required
        [OdooProperty("partner_id")]
        public long PartnerId { get; set; }

        // res.partner
        // required
        [OdooProperty("partner_invoice_id")]
        public long PartnerInvoiceId { get; set; }

        // res.partner
        // required
        [OdooProperty("partner_shipping_id")]
        public long PartnerShippingId { get; set; }

        // product.pricelist
        // required
        [OdooProperty("pricelist_id")]
        public long PricelistId { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        // account.analytic.account
        [OdooProperty("analytic_account_id")]
        public long? AnalyticAccountId { get; set; }

        // sale.order.line
        [OdooProperty("order_line")]
        public long[] OrderLine { get; set; }

        [OdooProperty("invoice_count")]
        public int? InvoiceCount { get; set; }

        // account.move
        [OdooProperty("invoice_ids")]
        public long[] InvoiceIds { get; set; }

        [OdooProperty("invoice_status")]
        public InvoiceStatusOdooEnum? InvoiceStatus { get; set; }

        [OdooProperty("note")]
        public string Note { get; set; }

        [OdooProperty("amount_untaxed")]
        public decimal? AmountUntaxed { get; set; }

        [OdooProperty("amount_by_group")]
        public string AmountByGroup { get; set; }

        [OdooProperty("amount_tax")]
        public decimal? AmountTax { get; set; }

        [OdooProperty("amount_total")]
        public decimal? AmountTotal { get; set; }

        [OdooProperty("currency_rate")]
        public double? CurrencyRate { get; set; }

        // account.payment.term
        [OdooProperty("payment_term_id")]
        public long? PaymentTermId { get; set; }

        // account.fiscal.position
        [OdooProperty("fiscal_position_id")]
        public long? FiscalPositionId { get; set; }

        // res.company
        // required
        [OdooProperty("company_id")]
        public long CompanyId { get; set; }

        // crm.team
        [OdooProperty("team_id")]
        public long? TeamId { get; set; }

        [OdooProperty("signature")]
        public string Signature { get; set; }

        [OdooProperty("signed_by")]
        public string SignedBy { get; set; }

        [OdooProperty("signed_on")]
        public DateTime? SignedOn { get; set; }

        [OdooProperty("commitment_date")]
        public DateTime? CommitmentDate { get; set; }

        [OdooProperty("expected_date")]
        public DateTime? ExpectedDate { get; set; }

        [OdooProperty("amount_undiscounted")]
        public double? AmountUndiscounted { get; set; }

        [OdooProperty("type_name")]
        public string TypeName { get; set; }

        // payment.transaction
        [OdooProperty("transaction_ids")]
        public long[] TransactionIds { get; set; }

        // payment.transaction
        [OdooProperty("authorized_transaction_ids")]
        public long[] AuthorizedTransactionIds { get; set; }

        [OdooProperty("show_update_pricelist")]
        public bool? ShowUpdatePricelist { get; set; }

        // crm.tag
        [OdooProperty("tag_ids")]
        public long[] TagIds { get; set; }

        // sale.order.template
        [OdooProperty("sale_order_template_id")]
        public long? SaleOrderTemplateId { get; set; }

        // sale.order.option
        [OdooProperty("sale_order_option_ids")]
        public long[] SaleOrderOptionIds { get; set; }

        [OdooProperty("purchase_order_count")]
        public int? PurchaseOrderCount { get; set; }

        // utm.campaign
        [OdooProperty("campaign_id")]
        public long? CampaignId { get; set; }

        // utm.source
        [OdooProperty("source_id")]
        public long? SourceId { get; set; }

        // utm.medium
        [OdooProperty("medium_id")]
        public long? MediumId { get; set; }

        // mail.activity
        [OdooProperty("activity_ids")]
        public long[] ActivityIds { get; set; }

        // res.users
        [OdooProperty("activity_user_id")]
        public long? ActivityUserId { get; set; }

        // mail.activity.type
        [OdooProperty("activity_type_id")]
        public long? ActivityTypeId { get; set; }

        [OdooProperty("activity_type_icon")]
        public string ActivityTypeIcon { get; set; }

        [OdooProperty("activity_date_deadline")]
        public DateTime? ActivityDateDeadline { get; set; }

        [OdooProperty("activity_summary")]
        public string ActivitySummary { get; set; }

       
        [OdooProperty("activity_exception_icon")]
        public string ActivityExceptionIcon { get; set; }

        [OdooProperty("message_is_follower")]
        public bool? MessageIsFollower { get; set; }

        // mail.followers
        [OdooProperty("message_follower_ids")]
        public long[] MessageFollowerIds { get; set; }

        // res.partner
        [OdooProperty("message_partner_ids")]
        public long[] MessagePartnerIds { get; set; }

        // mail.channel
        [OdooProperty("message_channel_ids")]
        public long[] MessageChannelIds { get; set; }

        // mail.message
        [OdooProperty("message_ids")]
        public long[] MessageIds { get; set; }

        [OdooProperty("message_unread")]
        public bool? MessageUnread { get; set; }

        [OdooProperty("message_unread_counter")]
        public int? MessageUnreadCounter { get; set; }

        [OdooProperty("message_needaction")]
        public bool? MessageNeedaction { get; set; }

        [OdooProperty("message_needaction_counter")]
        public int? MessageNeedactionCounter { get; set; }

        [OdooProperty("message_has_error")]
        public bool? MessageHasError { get; set; }

        [OdooProperty("message_has_error_counter")]
        public int? MessageHasErrorCounter { get; set; }

        [OdooProperty("message_attachment_count")]
        public int? MessageAttachmentCount { get; set; }

        // ir.attachment
        [OdooProperty("message_main_attachment_id")]
        public long? MessageMainAttachmentId { get; set; }

        // mail.message
        [OdooProperty("website_message_ids")]
        public long[] WebsiteMessageIds { get; set; }

        [OdooProperty("message_has_sms_error")]
        public bool? MessageHasSmsError { get; set; }

        [OdooProperty("access_url")]
        public string AccessUrl { get; set; }

        [OdooProperty("access_token")]
        public string AccessToken { get; set; }

        [OdooProperty("access_warning")]
        public string AccessWarning { get; set; }

        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("display_name")]
        public string DisplayName { get; set; }

        // res.users
        [OdooProperty("create_uid")]
        public long? CreateUid { get; set; }

        // res.users
        [OdooProperty("write_uid")]
        public long? WriteUid { get; set; }

        [OdooProperty("write_date")]
        public DateTime? WriteDate { get; set; }

        [OdooProperty("__last_update")]
        public DateTime? LastUpdate { get; set; }
    }


    public enum StatusOdooEnum
    {
        [EnumMember(Value = "draft")]
        Quotation = 1,

        [EnumMember(Value = "sent")]
        QuotationSent = 2,

        [EnumMember(Value = "sale")]
        SalesOrder = 3,

        [EnumMember(Value = "done")]
        Locked = 4,

        [EnumMember(Value = "cancel")]
        Cancelled = 5,
    }


    public enum InvoiceStatusOdooEnum
    {
        [EnumMember(Value = "upselling")]
        UpsellingOpportunity = 1,

        [EnumMember(Value = "invoiced")]
        FullyInvoiced = 2,

        [EnumMember(Value = "to invoice")]
        ToInvoice = 3,

        [EnumMember(Value = "no")]
        NothingToInvoice = 4,
    }
}