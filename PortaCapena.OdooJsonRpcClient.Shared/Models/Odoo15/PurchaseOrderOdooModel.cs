using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("purchase.order")]
    public class PurchaseOrderOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("priority")]
        public PriorityPurchaseOrderOdooEnum? Priority { get; set; }

        [OdooProperty("origin")]
        public string Origin { get; set; }

        [OdooProperty("partner_ref")]
        public string PartnerRef { get; set; }

        // required
        [OdooProperty("date_order")]
        public DateTime DateOrder { get; set; }

        [OdooProperty("date_approve")]
        public DateTime? DateApprove { get; set; }

        // res.partner
        // required
        [OdooProperty("partner_id")]
        public long PartnerId { get; set; }

        // res.partner
        [OdooProperty("dest_address_id")]
        public long? DestAddressId { get; set; }

        // res.currency
        // required
        [OdooProperty("currency_id")]
        public long CurrencyId { get; set; }

        [OdooProperty("state")]
        public StatusPurchaseOrderOdooEnum? State { get; set; }

        // purchase.order.line
        [OdooProperty("order_line")]
        public long[] OrderLine { get; set; }

        [OdooProperty("notes")]
        public string Notes { get; set; }

        [OdooProperty("invoice_count")]
        public int? InvoiceCount { get; set; }

        // account.move
        [OdooProperty("invoice_ids")]
        public long[] InvoiceIds { get; set; }

        [OdooProperty("invoice_status")]
        public BillingStatusPurchaseOrderOdooEnum? InvoiceStatus { get; set; }

        [OdooProperty("date_planned")]
        public DateTime? DatePlanned { get; set; }

        [OdooProperty("date_calendar_start")]
        public DateTime? DateCalendarStart { get; set; }

        [OdooProperty("amount_untaxed")]
        public decimal? AmountUntaxed { get; set; }

        [OdooProperty("amount_tax")]
        public decimal? AmountTax { get; set; }

        [OdooProperty("amount_total")]
        public decimal? AmountTotal { get; set; }

        // account.fiscal.position
        [OdooProperty("fiscal_position_id")]
        public long? FiscalPositionId { get; set; }

        // account.payment.term
        [OdooProperty("payment_term_id")]
        public long? PaymentTermId { get; set; }

        // account.incoterms
        [OdooProperty("incoterm_id")]
        public long? IncotermId { get; set; }

        // product.product
        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        // res.users
        [OdooProperty("user_id")]
        public long? UserId { get; set; }

        // res.company
        // required
        [OdooProperty("company_id")]
        public long CompanyId { get; set; }

        [OdooProperty("currency_rate")]
        public double? CurrencyRate { get; set; }

        [OdooProperty("mail_reminder_confirmed")]
        public bool? MailReminderConfirmed { get; set; }

        [OdooProperty("mail_reception_confirmed")]
        public bool? MailReceptionConfirmed { get; set; }

        [OdooProperty("receipt_reminder_email")]
        public bool? ReceiptReminderEmail { get; set; }

        [OdooProperty("reminder_date_before_receipt")]
        public int? ReminderDateBeforeReceipt { get; set; }

        [OdooProperty("sale_order_count")]
        public int? SaleOrderCount { get; set; }

        // mail.activity
        [OdooProperty("activity_ids")]
        public long[] ActivityIds { get; set; }

        [OdooProperty("activity_state")]
        public ActivityStatePurchaseOrderOdooEnum? ActivityState { get; set; }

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

        [OdooProperty("activity_exception_decoration")]
        public ActivityExceptionDecorationPurchaseOrderOdooEnum? ActivityExceptionDecoration { get; set; }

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

        [OdooProperty("create_date")]
        public DateTime? CreateDate { get; set; }

        // res.users
        [OdooProperty("write_uid")]
        public long? WriteUid { get; set; }

        [OdooProperty("write_date")]
        public DateTime? WriteDate { get; set; }

        [OdooProperty("__last_update")]
        public DateTime? LastUpdate { get; set; }

        [OdooProperty("x_studio_pickup_date")]
        public DateTime? XStudioPickupDate { get; set; }

        [OdooProperty("x_studio_sent_to_exact")]
        public bool? XStudioSentToExact { get; set; }

        [OdooProperty("x_studio_pickup_address")]
        public string XStudioPickupAddress { get; set; }
    }


    public enum PriorityPurchaseOrderOdooEnum
    {
        [EnumMember(Value = "0")]
        Normal = 1,

        [EnumMember(Value = "1")]
        Urgent = 2,
    }


    public enum StatusPurchaseOrderOdooEnum
    {
        [EnumMember(Value = "draft")]
        RFQ = 1,

        [EnumMember(Value = "sent")]
        RFQSent = 2,

        [EnumMember(Value = "to approve")]
        ToApprove = 3,

        [EnumMember(Value = "purchase")]
        PurchaseOrder = 4,

        [EnumMember(Value = "done")]
        Locked = 5,

        [EnumMember(Value = "cancel")]
        Cancelled = 6,
    }


    public enum BillingStatusPurchaseOrderOdooEnum
    {
        [EnumMember(Value = "no")]
        NothingToBill = 1,

        [EnumMember(Value = "to invoice")]
        WaitingBills = 2,

        [EnumMember(Value = "invoiced")]
        FullyBilled = 3,
    }


    // Status based on activities
    // Overdue: Due date is already passed
    // Today: Activity date is today
    // Planned: Future activities.
    public enum ActivityStatePurchaseOrderOdooEnum
    {
        [EnumMember(Value = "overdue")]
        Overdue = 1,

        [EnumMember(Value = "today")]
        Today = 2,

        [EnumMember(Value = "planned")]
        Planned = 3,
    }


    // Type of the exception activity on record.
    public enum ActivityExceptionDecorationPurchaseOrderOdooEnum
    {
        [EnumMember(Value = "warning")]
        Alert = 1,

        [EnumMember(Value = "danger")]
        Error = 2,
    }


}