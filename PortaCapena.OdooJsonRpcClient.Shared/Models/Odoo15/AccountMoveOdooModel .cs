using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("account.move")]
    public class AccountMoveOdooModel : IOdooModel
    {

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("highest_name")]
        public string HighestName { get; set; }

        [OdooProperty("show_name_warning")]
        public bool? ShowNameWarning { get; set; }

        // required
        [OdooProperty("date")]
        public DateTime Date { get; set; }

        [OdooProperty("ref")]
        public string Ref { get; set; }

        [OdooProperty("narration")]
        public string Narration { get; set; }

        // required
        [OdooProperty("state")]
        public StatusAccountMoveOdooEnum State { get; set; }

        [OdooProperty("posted_before")]
        public bool? PostedBefore { get; set; }

        // required
        [OdooProperty("move_type")]
        public TypeAccountMoveOdooEnum MoveType { get; set; }

        [OdooProperty("type_name")]
        public string TypeName { get; set; }

        [OdooProperty("to_check")]
        public bool? ToCheck { get; set; }

        // account.journal
        // required
        [OdooProperty("journal_id")]
        public long JournalId { get; set; }

        // account.journal
        [OdooProperty("suitable_journal_ids")]
        public long[] SuitableJournalIds { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        // res.currency
        [OdooProperty("company_currency_id")]
        public long? CompanyCurrencyId { get; set; }

        // res.currency
        // required
        [OdooProperty("currency_id")]
        public long CurrencyId { get; set; }

        // account.move.line
        [OdooProperty("line_ids")]
        public long[] LineIds { get; set; }

        // res.partner
        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        // res.partner
        [OdooProperty("commercial_partner_id")]
        public long? CommercialPartnerId { get; set; }

        [OdooProperty("country_code")]
        public string CountryCode { get; set; }

        // res.users
        [OdooProperty("user_id")]
        public long? UserId { get; set; }

        [OdooProperty("is_move_sent")]
        public bool? IsMoveSent { get; set; }

        // res.partner.bank
        [OdooProperty("partner_bank_id")]
        public long? PartnerBankId { get; set; }

        [OdooProperty("payment_reference")]
        public string PaymentReference { get; set; }

        // account.payment
        [OdooProperty("payment_id")]
        public long? PaymentId { get; set; }

        // account.bank.statement.line
        [OdooProperty("statement_line_id")]
        public long? StatementLineId { get; set; }

        [OdooProperty("amount_untaxed")]
        public decimal? AmountUntaxed { get; set; }

        [OdooProperty("amount_tax")]
        public decimal? AmountTax { get; set; }

        [OdooProperty("amount_total")]
        public decimal? AmountTotal { get; set; }

        [OdooProperty("amount_residual")]
        public decimal? AmountResidual { get; set; }

        [OdooProperty("amount_untaxed_signed")]
        public decimal? AmountUntaxedSigned { get; set; }

        [OdooProperty("amount_tax_signed")]
        public decimal? AmountTaxSigned { get; set; }

        [OdooProperty("amount_total_signed")]
        public decimal? AmountTotalSigned { get; set; }

        [OdooProperty("amount_residual_signed")]
        public decimal? AmountResidualSigned { get; set; }

        [OdooProperty("amount_by_group")]
        public string AmountByGroup { get; set; }

        [OdooProperty("payment_state")]
        public PaymentStatusAccountMoveOdooEnum? PaymentState { get; set; }

        // account.partial.reconcile
        [OdooProperty("tax_cash_basis_rec_id")]
        public long? TaxCashBasisRecId { get; set; }

        // account.move
        [OdooProperty("tax_cash_basis_move_id")]
        public long? TaxCashBasisMoveId { get; set; }

        [OdooProperty("auto_post")]
        public bool? AutoPost { get; set; }

        // account.move
        [OdooProperty("reversed_entry_id")]
        public long? ReversedEntryId { get; set; }

        // account.fiscal.position
        [OdooProperty("fiscal_position_id")]
        public long? FiscalPositionId { get; set; }

        // res.users
        [OdooProperty("invoice_user_id")]
        public long? InvoiceUserId { get; set; }

        [OdooProperty("invoice_date")]
        public DateTime? InvoiceDate { get; set; }

        [OdooProperty("invoice_date_due")]
        public DateTime? InvoiceDateDue { get; set; }

        [OdooProperty("invoice_origin")]
        public string InvoiceOrigin { get; set; }

        // account.payment.term
        [OdooProperty("invoice_payment_term_id")]
        public long? InvoicePaymentTermId { get; set; }

        // account.move.line
        [OdooProperty("invoice_line_ids")]
        public long[] InvoiceLineIds { get; set; }

        // account.incoterms
        [OdooProperty("invoice_incoterm_id")]
        public long? InvoiceIncotermId { get; set; }

        [OdooProperty("display_qr_code")]
        public bool? DisplayQrCode { get; set; }

        [OdooProperty("qr_code_method")]
        public PaymentQRCodeAccountMoveOdooEnum? QrCodeMethod { get; set; }

        [OdooProperty("invoice_outstanding_credits_debits_widget")]
        public string InvoiceOutstandingCreditsDebitsWidget { get; set; }

        [OdooProperty("invoice_has_outstanding")]
        public bool? InvoiceHasOutstanding { get; set; }

        [OdooProperty("invoice_payments_widget")]
        public string InvoicePaymentsWidget { get; set; }

        // account.move
        [OdooProperty("invoice_vendor_bill_id")]
        public long? InvoiceVendorBillId { get; set; }

        [OdooProperty("invoice_source_email")]
        public string InvoiceSourceEmail { get; set; }

        [OdooProperty("invoice_partner_display_name")]
        public string InvoicePartnerDisplayName { get; set; }

        // account.cash.rounding
        [OdooProperty("invoice_cash_rounding_id")]
        public long? InvoiceCashRoundingId { get; set; }

        [OdooProperty("invoice_filter_type_domain")]
        public string InvoiceFilterTypeDomain { get; set; }

        // res.partner
        [OdooProperty("bank_partner_id")]
        public long? BankPartnerId { get; set; }

        [OdooProperty("invoice_has_matching_suspense_amount")]
        public bool? InvoiceHasMatchingSuspenseAmount { get; set; }

        [OdooProperty("tax_lock_date_message")]
        public string TaxLockDateMessage { get; set; }

        [OdooProperty("has_reconciled_entries")]
        public bool? HasReconciledEntries { get; set; }

        [OdooProperty("show_reset_to_draft_button")]
        public bool? ShowResetToDraftButton { get; set; }

        [OdooProperty("restrict_mode_hash_table")]
        public bool? RestrictModeHashTable { get; set; }

        [OdooProperty("secure_sequence_number")]
        public int? SecureSequenceNumber { get; set; }

        [OdooProperty("inalterable_hash")]
        public string InalterableHash { get; set; }

        [OdooProperty("string_to_hash")]
        public string StringToHash { get; set; }

        // ir.attachment
        [OdooProperty("attachment_ids")]
        public long[] AttachmentIds { get; set; }

        [OdooProperty("payment_state_before_switch")]
        public string PaymentStateBeforeSwitch { get; set; }

        // account.edi.document
        [OdooProperty("edi_document_ids")]
        public long[] EdiDocumentIds { get; set; }

        [OdooProperty("edi_state")]
        public ElectronicInvoicingAccountMoveOdooEnum? EdiState { get; set; }

        [OdooProperty("edi_error_count")]
        public int? EdiErrorCount { get; set; }

        [OdooProperty("edi_web_services_to_process")]
        public string EdiWebServicesToProcess { get; set; }

        [OdooProperty("edi_show_cancel_button")]
        public bool? EdiShowCancelButton { get; set; }

        [OdooProperty("duplicated_vendor_ref")]
        public string DuplicatedVendorRef { get; set; }

        // required
        [OdooProperty("extract_state")]
        public ExtractStateAccountMoveOdooEnum ExtractState { get; set; }

        [OdooProperty("extract_status_code")]
        public int? ExtractStatusCode { get; set; }

        [OdooProperty("extract_error_message")]
        public string ExtractErrorMessage { get; set; }

        [OdooProperty("extract_remote_id")]
        public int? ExtractRemoteId { get; set; }

        // account.invoice_extract.words
        [OdooProperty("extract_word_ids")]
        public long[] ExtractWordIds { get; set; }

        [OdooProperty("extract_can_show_resend_button")]
        public bool? ExtractCanShowResendButton { get; set; }

        [OdooProperty("extract_can_show_send_button")]
        public bool? ExtractCanShowSendButton { get; set; }

        // payment.transaction
        [OdooProperty("transaction_ids")]
        public long[] TransactionIds { get; set; }

        // payment.transaction
        [OdooProperty("authorized_transaction_ids")]
        public long[] AuthorizedTransactionIds { get; set; }

        // purchase.bill.union
        [OdooProperty("purchase_vendor_bill_id")]
        public long? PurchaseVendorBillId { get; set; }

        // purchase.order
        [OdooProperty("purchase_id")]
        public long? PurchaseId { get; set; }

        // account.transfer.model
        [OdooProperty("transfer_model_id")]
        public long? TransferModelId { get; set; }

        [OdooProperty("tax_closing_end_date")]
        public DateTime? TaxClosingEndDate { get; set; }

        [OdooProperty("tax_report_control_error")]
        public bool? TaxReportControlError { get; set; }

        // crm.team
        [OdooProperty("team_id")]
        public long? TeamId { get; set; }

        // res.partner
        [OdooProperty("partner_shipping_id")]
        public long? PartnerShippingId { get; set; }

        // account.asset
        [OdooProperty("asset_id")]
        public long? AssetId { get; set; }

        [OdooProperty("asset_asset_type")]
        public AssetTypeAccountMoveOdooEnum? AssetAssetType { get; set; }

        [OdooProperty("asset_remaining_value")]
        public decimal? AssetRemainingValue { get; set; }

        [OdooProperty("asset_depreciated_value")]
        public decimal? AssetDepreciatedValue { get; set; }

        [OdooProperty("asset_manually_modified")]
        public bool? AssetManuallyModified { get; set; }

        [OdooProperty("asset_value_change")]
        public bool? AssetValueChange { get; set; }

        // account.asset
        [OdooProperty("asset_ids")]
        public long[] AssetIds { get; set; }

        [OdooProperty("asset_ids_display_name")]
        public string AssetIdsDisplayName { get; set; }

        [OdooProperty("asset_id_display_name")]
        public string AssetIdDisplayName { get; set; }

        [OdooProperty("number_asset_ids")]
        public int? NumberAssetIds { get; set; }

        [OdooProperty("draft_asset_ids")]
        public bool? DraftAssetIds { get; set; }

        // account.move
        [OdooProperty("reversal_move_id")]
        public long[] ReversalMoveId { get; set; }

        // account.account
        [OdooProperty("l10n_de_datev_main_account_id")]
        public long? L10nDeDatevMainAccountId { get; set; }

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

        [OdooProperty("activity_state")]
        public ActivityStateAccountMoveOdooEnum? ActivityState { get; set; }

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
        public ActivityExceptionDecorationAccountMoveOdooEnum? ActivityExceptionDecoration { get; set; }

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

        [OdooProperty("sequence_prefix")]
        public string SequencePrefix { get; set; }

        [OdooProperty("sequence_number")]
        public int? SequenceNumber { get; set; }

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

        [OdooProperty("x_studio_is_sent_to_exact")]
        public bool? XStudioIsSentToExact { get; set; }

        [OdooProperty("x_studio_char_field_paYL8")]
        public string XStudioCharFieldPayl8 { get; set; }

        [OdooProperty("x_studio_is300")]
        public bool? XStudioIs300 { get; set; }

        [OdooProperty("x_studio_char_field_M658o")]
        public string XStudioCharFieldM658o { get; set; }

        [OdooProperty("x_studio_char_field_uGHuy")]
        public string XStudioCharFieldUghuy { get; set; }
    }


    public enum StatusAccountMoveOdooEnum
    {
        [EnumMember(Value = "draft")]
        Draft = 1,

        [EnumMember(Value = "posted")]
        Posted = 2,

        [EnumMember(Value = "cancel")]
        Cancelled = 3,
    }


    public enum TypeAccountMoveOdooEnum
    {
        [EnumMember(Value = "entry")]
        JournalEntry = 1,

        [EnumMember(Value = "out_invoice")]
        CustomerInvoice = 2,

        [EnumMember(Value = "out_refund")]
        CustomerCreditNote = 3,

        [EnumMember(Value = "in_invoice")]
        VendorBill = 4,

        [EnumMember(Value = "in_refund")]
        VendorCreditNote = 5,

        [EnumMember(Value = "out_receipt")]
        SalesReceipt = 6,

        [EnumMember(Value = "in_receipt")]
        PurchaseReceipt = 7,
    }


    public enum PaymentStatusAccountMoveOdooEnum
    {
        [EnumMember(Value = "not_paid")]
        NotPaid = 1,

        [EnumMember(Value = "in_payment")]
        InPayment = 2,

        [EnumMember(Value = "paid")]
        Paid = 3,

        [EnumMember(Value = "partial")]
        PartiallyPaid = 4,

        [EnumMember(Value = "reversed")]
        Reversed = 5,

        [EnumMember(Value = "invoicing_legacy")]
        InvoicingAppLegacy = 6,
    }


    // Type of QR-code to be generated for the payment of this invoice, when printing it. If left blank, the first available and usable method will be used.
    public enum PaymentQRCodeAccountMoveOdooEnum
    {
        [EnumMember(Value = "sct_qr")]
        SEPACreditTransferQR = 1,
    }


    // The aggregated state of all the EDIs of this move
    public enum ElectronicInvoicingAccountMoveOdooEnum
    {
        [EnumMember(Value = "to_send")]
        ToSend = 1,

        [EnumMember(Value = "sent")]
        Sent = 2,

        [EnumMember(Value = "to_cancel")]
        ToCancel = 3,

        [EnumMember(Value = "cancelled")]
        Cancelled = 4,
    }


    public enum ExtractStateAccountMoveOdooEnum
    {
        [EnumMember(Value = "no_extract_requested")]
        NoExtractRequested = 1,

        [EnumMember(Value = "not_enough_credit")]
        NotEnoughCredit = 2,

        [EnumMember(Value = "error_status")]
        AnErrorOccurred = 3,

        [EnumMember(Value = "waiting_extraction")]
        WaitingExtraction = 4,

        [EnumMember(Value = "extract_not_ready")]
        WaitingExtractionButItIsNotReady = 5,

        [EnumMember(Value = "waiting_validation")]
        WaitingValidation = 6,

        [EnumMember(Value = "done")]
        CompletedFlow = 7,
    }


    public enum AssetTypeAccountMoveOdooEnum
    {
        [EnumMember(Value = "sale")]
        SaleRevenueRecognition = 1,

        [EnumMember(Value = "purchase")]
        PurchaseAsset = 2,

        [EnumMember(Value = "expense")]
        DeferredExpense = 3,
    }


    // Status based on activities
    // Overdue: Due date is already passed
    // Today: Activity date is today
    // Planned: Future activities.
    public enum ActivityStateAccountMoveOdooEnum
    {
        [EnumMember(Value = "overdue")]
        Overdue = 1,

        [EnumMember(Value = "today")]
        Today = 2,

        [EnumMember(Value = "planned")]
        Planned = 3,
    }


    // Type of the exception activity on record.
    public enum ActivityExceptionDecorationAccountMoveOdooEnum
    {
        [EnumMember(Value = "warning")]
        Alert = 1,

        [EnumMember(Value = "danger")]
        Error = 2,
    }

}