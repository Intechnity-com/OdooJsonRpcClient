using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("res.company")]
    public class CompanyOdooDto : IOdooModel
    {

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        // res.company
        [OdooProperty("parent_id")]
        public long? ParentId { get; set; }

        // res.company
        [OdooProperty("child_ids")]
        public long[] ChildIds { get; set; }

        // res.partner
        [OdooProperty("partner_id")]
        public long PartnerId { get; set; }

        [OdooProperty("report_header")]
        public string ReportHeader { get; set; }

        [OdooProperty("report_footer")]
        public string ReportFooter { get; set; }

        [OdooProperty("logo")]
        public string Logo { get; set; }

        [OdooProperty("logo_web")]
        public string LogoWeb { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long CurrencyId { get; set; }

        // res.users
        [OdooProperty("user_ids")]
        public long[] UserIds { get; set; }

        [OdooProperty("street")]
        public string Street { get; set; }

        [OdooProperty("street2")]
        public string Street2 { get; set; }

        [OdooProperty("zip")]
        public string Zip { get; set; }

        [OdooProperty("city")]
        public string City { get; set; }

        // res.country.state
        [OdooProperty("state_id")]
        public long? StateId { get; set; }

        // res.partner.bank
        [OdooProperty("bank_ids")]
        public long[] BankIds { get; set; }

        // res.country
        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooProperty("email")]
        public string Email { get; set; }

        [OdooProperty("phone")]
        public string Phone { get; set; }

        [OdooProperty("website")]
        public string Website { get; set; }

        [OdooProperty("vat")]
        public string Vat { get; set; }

        [OdooProperty("company_registry")]
        public string CompanyRegistry { get; set; }

        // report.paperformat
        [OdooProperty("paperformat_id")]
        public long? PaperformatId { get; set; }

        // ir.ui.view
        [OdooProperty("external_report_layout_id")]
        public long? ExternalReportLayoutId { get; set; }

        [OdooProperty("base_onboarding_company_state")]
        public string BaseOnboardingCompanyState { get; set; }

        [OdooProperty("favicon")]
        public string Favicon { get; set; }

        [OdooProperty("font")]
        public string Font { get; set; }

        [OdooProperty("primary_color")]
        public string PrimaryColor { get; set; }

        [OdooProperty("secondary_color")]
        public string SecondaryColor { get; set; }

        [OdooProperty("social_twitter")]
        public string SocialTwitter { get; set; }

        [OdooProperty("social_facebook")]
        public string SocialFacebook { get; set; }

        [OdooProperty("social_github")]
        public string SocialGithub { get; set; }

        [OdooProperty("social_linkedin")]
        public string SocialLinkedin { get; set; }

        [OdooProperty("social_youtube")]
        public string SocialYoutube { get; set; }

        [OdooProperty("social_instagram")]
        public string SocialInstagram { get; set; }

        // barcode.nomenclature
        [OdooProperty("nomenclature_id")]
        public long? NomenclatureId { get; set; }

        // resource.calendar
        [OdooProperty("resource_calendar_ids")]
        public long[] ResourceCalendarIds { get; set; }

        // resource.calendar
        [OdooProperty("resource_calendar_id")]
        public long? ResourceCalendarId { get; set; }

        [OdooProperty("catchall_email")]
        public string CatchallEmail { get; set; }

        [OdooProperty("catchall_formatted")]
        public string CatchallFormatted { get; set; }

        [OdooProperty("email_formatted")]
        public string EmailFormatted { get; set; }

        [OdooProperty("partner_gid")]
        public int? PartnerGid { get; set; }

        [OdooProperty("snailmail_color")]
        public bool? SnailmailColor { get; set; }

        [OdooProperty("snailmail_cover")]
        public bool? SnailmailCover { get; set; }

        [OdooProperty("snailmail_duplex")]
        public bool? SnailmailDuplex { get; set; }

        [OdooProperty("fiscalyear_last_day")]
        public int FiscalyearLastDay { get; set; }

        [OdooProperty("fiscalyear_last_month")]
        public string FiscalyearLastMonth { get; set; }

        [OdooProperty("period_lock_date")]
        public DateTime? PeriodLockDate { get; set; }

        [OdooProperty("fiscalyear_lock_date")]
        public DateTime? FiscalyearLockDate { get; set; }

        [OdooProperty("tax_lock_date")]
        public DateTime? TaxLockDate { get; set; }

        // account.account
        [OdooProperty("transfer_account_id")]
        public long? TransferAccountId { get; set; }

        [OdooProperty("expects_chart_of_accounts")]
        public bool? ExpectsChartOfAccounts { get; set; }

        // account.chart.template
        [OdooProperty("chart_template_id")]
        public long? ChartTemplateId { get; set; }

        [OdooProperty("bank_account_code_prefix")]
        public string BankAccountCodePrefix { get; set; }

        [OdooProperty("cash_account_code_prefix")]
        public string CashAccountCodePrefix { get; set; }

        // account.account
        [OdooProperty("default_cash_difference_income_account_id")]
        public long? DefaultCashDifferenceIncomeAccountId { get; set; }

        // account.account
        [OdooProperty("default_cash_difference_expense_account_id")]
        public long? DefaultCashDifferenceExpenseAccountId { get; set; }

        // account.account
        [OdooProperty("account_journal_suspense_account_id")]
        public long? AccountJournalSuspenseAccountId { get; set; }

        [OdooProperty("transfer_account_code_prefix")]
        public string TransferAccountCodePrefix { get; set; }

        // account.tax
        [OdooProperty("account_sale_tax_id")]
        public long? AccountSaleTaxId { get; set; }

        // account.tax
        [OdooProperty("account_purchase_tax_id")]
        public long? AccountPurchaseTaxId { get; set; }

        [OdooProperty("tax_calculation_rounding_method")]
        public string TaxCalculationRoundingMethod { get; set; }

        // account.journal
        [OdooProperty("currency_exchange_journal_id")]
        public long? CurrencyExchangeJournalId { get; set; }

        // account.account
        [OdooProperty("income_currency_exchange_account_id")]
        public long? IncomeCurrencyExchangeAccountId { get; set; }

        // account.account
        [OdooProperty("expense_currency_exchange_account_id")]
        public long? ExpenseCurrencyExchangeAccountId { get; set; }

        [OdooProperty("anglo_saxon_accounting")]
        public bool? AngloSaxonAccounting { get; set; }

        // account.account
        [OdooProperty("property_stock_account_input_categ_id")]
        public long? PropertyStockAccountInputCategId { get; set; }

        // account.account
        [OdooProperty("property_stock_account_output_categ_id")]
        public long? PropertyStockAccountOutputCategId { get; set; }

        // account.account
        [OdooProperty("property_stock_valuation_account_id")]
        public long? PropertyStockValuationAccountId { get; set; }

        // account.journal
        [OdooProperty("bank_journal_ids")]
        public long[] BankJournalIds { get; set; }

        [OdooProperty("tax_exigibility")]
        public bool? TaxExigibility { get; set; }

        // res.country
        [OdooProperty("account_tax_fiscal_country_id")]
        public long? AccountTaxFiscalCountryId { get; set; }

        // account.incoterms
        [OdooProperty("incoterm_id")]
        public long? IncotermId { get; set; }

        [OdooProperty("qr_code")]
        public bool? QrCode { get; set; }

        [OdooProperty("invoice_is_email")]
        public bool? InvoiceIsEmail { get; set; }

        [OdooProperty("invoice_is_print")]
        public bool? InvoiceIsPrint { get; set; }

        // account.move
        [OdooProperty("account_opening_move_id")]
        public long? AccountOpeningMoveId { get; set; }

        // account.journal
        [OdooProperty("account_opening_journal_id")]
        public long? AccountOpeningJournalId { get; set; }

        [OdooProperty("account_opening_date")]
        public DateTime AccountOpeningDate { get; set; }

        [OdooProperty("account_setup_bank_data_state")]
        public string AccountSetupBankDataState { get; set; }

        [OdooProperty("account_setup_fy_data_state")]
        public string AccountSetupFyDataState { get; set; }

        [OdooProperty("account_setup_coa_state")]
        public string AccountSetupCoaState { get; set; }

        [OdooProperty("account_onboarding_invoice_layout_state")]
        public string AccountOnboardingInvoiceLayoutState { get; set; }

        [OdooProperty("account_onboarding_create_invoice_state")]
        public string AccountOnboardingCreateInvoiceState { get; set; }

        [OdooProperty("account_onboarding_sale_tax_state")]
        public string AccountOnboardingSaleTaxState { get; set; }

        [OdooProperty("account_invoice_onboarding_state")]
        public string AccountInvoiceOnboardingState { get; set; }

        [OdooProperty("account_dashboard_onboarding_state")]
        public string AccountDashboardOnboardingState { get; set; }

        [OdooProperty("invoice_terms")]
        public string InvoiceTerms { get; set; }

        [OdooProperty("account_setup_bill_state")]
        public string AccountSetupBillState { get; set; }

        // account.account
        [OdooProperty("account_default_pos_receivable_account_id")]
        public long? AccountDefaultPosReceivableAccountId { get; set; }

        // account.account
        [OdooProperty("expense_accrual_account_id")]
        public long? ExpenseAccrualAccountId { get; set; }

        // account.account
        [OdooProperty("revenue_accrual_account_id")]
        public long? RevenueAccrualAccountId { get; set; }

        // account.journal
        [OdooProperty("automatic_entry_default_journal_id")]
        public long? AutomaticEntryDefaultJournalId { get; set; }

        [OdooProperty("country_code")]
        public string CountryCode { get; set; }

        // account.journal
        [OdooProperty("tax_cash_basis_journal_id")]
        public long? TaxCashBasisJournalId { get; set; }

        // account.account
        [OdooProperty("account_cash_basis_base_account_id")]
        public long? AccountCashBasisBaseAccountId { get; set; }

        // stock.location
        [OdooProperty("internal_transit_location_id")]
        public long? InternalTransitLocationId { get; set; }

        [OdooProperty("stock_move_email_validation")]
        public bool? StockMoveEmailValidation { get; set; }

        // mail.template
        [OdooProperty("stock_mail_confirmation_template_id")]
        public long? StockMailConfirmationTemplateId { get; set; }

        [OdooProperty("website_theme_onboarding_done")]
        public bool? WebsiteThemeOnboardingDone { get; set; }

        [OdooProperty("invoicing_switch_threshold")]
        public DateTime? InvoicingSwitchThreshold { get; set; }

        [OdooProperty("extract_show_ocr_option_selection")]
        public string ExtractShowOcrOptionSelection { get; set; }

        [OdooProperty("extract_single_line_per_tax")]
        public bool? ExtractSingleLinePerTax { get; set; }

        [OdooProperty("vat_check_vies")]
        public bool? VatCheckVies { get; set; }

        [OdooProperty("currency_interval_unit")]
        public string CurrencyIntervalUnit { get; set; }

        [OdooProperty("currency_next_execution_date")]
        public DateTime? CurrencyNextExecutionDate { get; set; }

        [OdooProperty("currency_provider")]
        public string CurrencyProvider { get; set; }

        [OdooProperty("documents_product_settings")]
        public bool? DocumentsProductSettings { get; set; }

        // documents.folder
        [OdooProperty("product_folder")]
        public long? ProductFolder { get; set; }

        // documents.tag
        [OdooProperty("product_tags")]
        public long[] ProductTags { get; set; }

        [OdooProperty("payment_acquirer_onboarding_state")]
        public string PaymentAcquirerOnboardingState { get; set; }

        [OdooProperty("payment_onboarding_payment_method")]
        public string PaymentOnboardingPaymentMethod { get; set; }

        [OdooProperty("po_lead")]
        public double PoLead { get; set; }

        [OdooProperty("po_lock")]
        public string PoLock { get; set; }

        [OdooProperty("po_double_validation")]
        public string PoDoubleValidation { get; set; }

        [OdooProperty("po_double_validation_amount")]
        public decimal? PoDoubleValidationAmount { get; set; }

        [OdooProperty("invoice_is_snailmail")]
        public bool? InvoiceIsSnailmail { get; set; }

        [OdooProperty("stock_move_sms_validation")]
        public bool? StockMoveSmsValidation { get; set; }

        // sms.template
        [OdooProperty("stock_sms_confirmation_template_id")]
        public long? StockSmsConfirmationTemplateId { get; set; }

        [OdooProperty("has_received_warning_stock_sms")]
        public bool? HasReceivedWarningStockSms { get; set; }

        [OdooProperty("totals_below_sections")]
        public bool? TotalsBelowSections { get; set; }

        [OdooProperty("account_tax_periodicity")]
        public string AccountTaxPeriodicity { get; set; }

        [OdooProperty("account_tax_periodicity_reminder_day")]
        public int? AccountTaxPeriodicityReminderDay { get; set; }

        [OdooProperty("account_tax_original_periodicity_reminder_day")]
        public int? AccountTaxOriginalPeriodicityReminderDay { get; set; }

        // account.journal
        [OdooProperty("account_tax_periodicity_journal_id")]
        public long? AccountTaxPeriodicityJournalId { get; set; }

        // mail.activity.type
        [OdooProperty("account_tax_next_activity_type")]
        public long? AccountTaxNextActivityType { get; set; }

        // account.journal
        [OdooProperty("account_revaluation_journal_id")]
        public long? AccountRevaluationJournalId { get; set; }

        // account.account
        [OdooProperty("account_revaluation_expense_provision_account_id")]
        public long? AccountRevaluationExpenseProvisionAccountId { get; set; }

        // account.account
        [OdooProperty("account_revaluation_income_provision_account_id")]
        public long? AccountRevaluationIncomeProvisionAccountId { get; set; }

        [OdooProperty("yodlee_access_token")]
        public string YodleeAccessToken { get; set; }

        [OdooProperty("yodlee_user_login")]
        public string YodleeUserLogin { get; set; }

        [OdooProperty("yodlee_user_password")]
        public string YodleeUserPassword { get; set; }

        [OdooProperty("yodlee_user_access_token")]
        public string YodleeUserAccessToken { get; set; }

        [OdooProperty("days_to_purchase")]
        public double? DaysToPurchase { get; set; }

        [OdooProperty("portal_confirmation_sign")]
        public bool? PortalConfirmationSign { get; set; }

        [OdooProperty("portal_confirmation_pay")]
        public bool? PortalConfirmationPay { get; set; }

        [OdooProperty("quotation_validity_days")]
        public int? QuotationValidityDays { get; set; }

        [OdooProperty("sale_quotation_onboarding_state")]
        public string SaleQuotationOnboardingState { get; set; }

        [OdooProperty("sale_onboarding_order_confirmation_state")]
        public string SaleOnboardingOrderConfirmationState { get; set; }

        [OdooProperty("sale_onboarding_sample_quotation_state")]
        public string SaleOnboardingSampleQuotationState { get; set; }

        [OdooProperty("sale_onboarding_payment_method")]
        public string SaleOnboardingPaymentMethod { get; set; }

        // account.account
        [OdooProperty("gain_account_id")]
        public long? GainAccountId { get; set; }

        // account.account
        [OdooProperty("loss_account_id")]
        public long? LossAccountId { get; set; }

        [OdooProperty("sepa_orgid_id")]
        public string SepaOrgidId { get; set; }

        [OdooProperty("sepa_orgid_issr")]
        public string SepaOrgidIssr { get; set; }

        [OdooProperty("sepa_initiating_party_name")]
        public string SepaInitiatingPartyName { get; set; }

        [OdooProperty("sepa_pain_version")]
        public string SepaPainVersion { get; set; }

        [OdooProperty("documents_account_settings")]
        public bool? DocumentsAccountSettings { get; set; }

        // documents.folder
        [OdooProperty("account_folder")]
        public long? AccountFolder { get; set; }

        // sale.order.template
        [OdooProperty("sale_order_template_id")]
        public long? SaleOrderTemplateId { get; set; }

        [OdooProperty("extra_hour")]
        public double? ExtraHour { get; set; }

        [OdooProperty("extra_day")]
        public double? ExtraDay { get; set; }

        [OdooProperty("min_extra_hour")]
        public int? MinExtraHour { get; set; }

        // product.product
        [OdooProperty("extra_product")]
        public long? ExtraProduct { get; set; }

        [OdooProperty("security_lead")]
        public double SecurityLead { get; set; }

        // stock.location
        [OdooProperty("rental_loc_id")]
        public long? RentalLocId { get; set; }

        [OdooProperty("padding_time")]
        public double? PaddingTime { get; set; }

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