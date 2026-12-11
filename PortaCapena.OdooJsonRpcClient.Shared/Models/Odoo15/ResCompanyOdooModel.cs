using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("res.company")]
    public class ResCompanyOdooModel : IOdooModel
    {
        // required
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
        // required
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
        // required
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
        public StateOfTheOnboardingCompanyStepResCompanyOdooEnum? BaseOnboardingCompanyState { get; set; }

        [OdooProperty("favicon")]
        public string Favicon { get; set; }

        [OdooProperty("font")]
        public FontResCompanyOdooEnum? Font { get; set; }

        [OdooProperty("primary_color")]
        public string PrimaryColor { get; set; }

        [OdooProperty("secondary_color")]
        public string SecondaryColor { get; set; }

        [OdooProperty("street_name")]
        public string StreetName { get; set; }

        [OdooProperty("street_number")]
        public string StreetNumber { get; set; }

        [OdooProperty("street_number2")]
        public string StreetNumber2 { get; set; }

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

        [OdooProperty("background_image")]
        public string BackgroundImage { get; set; }

        // required
        [OdooProperty("fiscalyear_last_day")]
        public int FiscalyearLastDay { get; set; }

        // required
        [OdooProperty("fiscalyear_last_month")]
        public FiscalyearLastMonthResCompanyOdooEnum FiscalyearLastMonth { get; set; }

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
        public TaxCalculationRoundingMethodResCompanyOdooEnum? TaxCalculationRoundingMethod { get; set; }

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

        // required
        [OdooProperty("account_opening_date")]
        public DateTime AccountOpeningDate { get; set; }

        [OdooProperty("account_setup_bank_data_state")]
        public StateOfTheOnboardingBankDataStepResCompanyOdooEnum? AccountSetupBankDataState { get; set; }

        [OdooProperty("account_setup_fy_data_state")]
        public StateOfTheOnboardingFiscalYearStepResCompanyOdooEnum? AccountSetupFyDataState { get; set; }

        [OdooProperty("account_setup_coa_state")]
        public StateOfTheOnboardingChartsOfAccountStepResCompanyOdooEnum? AccountSetupCoaState { get; set; }

        [OdooProperty("account_onboarding_invoice_layout_state")]
        public StateOfTheOnboardingInvoiceLayoutStepResCompanyOdooEnum? AccountOnboardingInvoiceLayoutState { get; set; }

        [OdooProperty("account_onboarding_create_invoice_state")]
        public StateOfTheOnboardingCreateInvoiceStepResCompanyOdooEnum? AccountOnboardingCreateInvoiceState { get; set; }

        [OdooProperty("account_onboarding_sale_tax_state")]
        public StateOfTheOnboardingSaleTaxStepResCompanyOdooEnum? AccountOnboardingSaleTaxState { get; set; }

        [OdooProperty("account_invoice_onboarding_state")]
        public StateOfTheAccountInvoiceOnboardingPanelResCompanyOdooEnum? AccountInvoiceOnboardingState { get; set; }

        [OdooProperty("account_dashboard_onboarding_state")]
        public StateOfTheAccountDashboardOnboardingPanelResCompanyOdooEnum? AccountDashboardOnboardingState { get; set; }

        [OdooProperty("invoice_terms")]
        public string InvoiceTerms { get; set; }

        [OdooProperty("account_setup_bill_state")]
        public StateOfTheOnboardingBillStepResCompanyOdooEnum? AccountSetupBillState { get; set; }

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

        [OdooProperty("invoicing_switch_threshold")]
        public DateTime? InvoicingSwitchThreshold { get; set; }

        [OdooProperty("extract_show_ocr_option_selection")]
        public SendModeOnInvoicesAttachmentsResCompanyOdooEnum? ExtractShowOcrOptionSelection { get; set; }

        [OdooProperty("extract_single_line_per_tax")]
        public bool? ExtractSingleLinePerTax { get; set; }

        [OdooProperty("vat_check_vies")]
        public bool? VatCheckVies { get; set; }

        [OdooProperty("currency_interval_unit")]
        public IntervalUnitResCompanyOdooEnum? CurrencyIntervalUnit { get; set; }

        [OdooProperty("currency_next_execution_date")]
        public DateTime? CurrencyNextExecutionDate { get; set; }

        [OdooProperty("currency_provider")]
        public ServiceProviderResCompanyOdooEnum? CurrencyProvider { get; set; }

        [OdooProperty("payment_acquirer_onboarding_state")]
        public StateOfTheOnboardingPaymentAcquirerStepResCompanyOdooEnum? PaymentAcquirerOnboardingState { get; set; }

        [OdooProperty("payment_onboarding_payment_method")]
        public SelectedOnboardingPaymentMethodResCompanyOdooEnum? PaymentOnboardingPaymentMethod { get; set; }

        // required
        [OdooProperty("po_lead")]
        public double PoLead { get; set; }

        [OdooProperty("po_lock")]
        public PurchaseOrderModificationResCompanyOdooEnum? PoLock { get; set; }

        [OdooProperty("po_double_validation")]
        public LevelsOfApprovalsResCompanyOdooEnum? PoDoubleValidation { get; set; }

        [OdooProperty("po_double_validation_amount")]
        public decimal? PoDoubleValidationAmount { get; set; }

        [OdooProperty("invoice_is_snailmail")]
        public bool? InvoiceIsSnailmail { get; set; }

        [OdooProperty("totals_below_sections")]
        public bool? TotalsBelowSections { get; set; }

        [OdooProperty("account_tax_periodicity")]
        public DelayUnitsResCompanyOdooEnum? AccountTaxPeriodicity { get; set; }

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

        // ir.sequence
        [OdooProperty("l10n_fr_closing_sequence_id")]
        public long? L10nFrClosingSequenceId { get; set; }

        [OdooProperty("siret")]
        public string Siret { get; set; }

        [OdooProperty("ape")]
        public string Ape { get; set; }

        [OdooProperty("portal_confirmation_sign")]
        public bool? PortalConfirmationSign { get; set; }

        [OdooProperty("portal_confirmation_pay")]
        public bool? PortalConfirmationPay { get; set; }

        [OdooProperty("quotation_validity_days")]
        public int? QuotationValidityDays { get; set; }

        [OdooProperty("sale_quotation_onboarding_state")]
        public StateOfTheSaleOnboardingPanelResCompanyOdooEnum? SaleQuotationOnboardingState { get; set; }

        [OdooProperty("sale_onboarding_order_confirmation_state")]
        public StateOfTheOnboardingConfirmationOrderStepResCompanyOdooEnum? SaleOnboardingOrderConfirmationState { get; set; }

        [OdooProperty("sale_onboarding_sample_quotation_state")]
        public StateOfTheOnboardingSampleQuotationStepResCompanyOdooEnum? SaleOnboardingSampleQuotationState { get; set; }

        [OdooProperty("sale_onboarding_payment_method")]
        public SaleOnboardingSelectedPaymentMethodResCompanyOdooEnum? SaleOnboardingPaymentMethod { get; set; }

        // account.account
        [OdooProperty("gain_account_id")]
        public long? GainAccountId { get; set; }

        // account.account
        [OdooProperty("loss_account_id")]
        public long? LossAccountId { get; set; }

        [OdooProperty("l10n_de_datev_consultant_number")]
        public string L10nDeDatevConsultantNumber { get; set; }

        [OdooProperty("l10n_de_datev_client_number")]
        public string L10nDeDatevClientNumber { get; set; }

        // sale.order.template
        [OdooProperty("sale_order_template_id")]
        public long? SaleOrderTemplateId { get; set; }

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


    public enum StateOfTheOnboardingCompanyStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum FontResCompanyOdooEnum
    {
        [EnumMember(Value = "Lato")]
        Lato = 1,

        [EnumMember(Value = "Roboto")]
        Roboto = 2,

        [EnumMember(Value = "Open_Sans")]
        OpenSans = 3,

        [EnumMember(Value = "Montserrat")]
        Montserrat = 4,

        [EnumMember(Value = "Oswald")]
        Oswald = 5,

        [EnumMember(Value = "Raleway")]
        Raleway = 6,
    }


    public enum FiscalyearLastMonthResCompanyOdooEnum
    {
        [EnumMember(Value = "1")]
        January = 1,

        [EnumMember(Value = "2")]
        February = 2,

        [EnumMember(Value = "3")]
        March = 3,

        [EnumMember(Value = "4")]
        April = 4,

        [EnumMember(Value = "5")]
        May = 5,

        [EnumMember(Value = "6")]
        June = 6,

        [EnumMember(Value = "7")]
        July = 7,

        [EnumMember(Value = "8")]
        August = 8,

        [EnumMember(Value = "9")]
        September = 9,

        [EnumMember(Value = "10")]
        October = 10,

        [EnumMember(Value = "11")]
        November = 11,

        [EnumMember(Value = "12")]
        December = 12,
    }


    public enum TaxCalculationRoundingMethodResCompanyOdooEnum
    {
        [EnumMember(Value = "round_per_line")]
        RoundPerLine = 1,

        [EnumMember(Value = "round_globally")]
        RoundGlobally = 2,
    }


    public enum StateOfTheOnboardingBankDataStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheOnboardingFiscalYearStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheOnboardingChartsOfAccountStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheOnboardingInvoiceLayoutStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheOnboardingCreateInvoiceStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheOnboardingSaleTaxStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheAccountInvoiceOnboardingPanelResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,

        [EnumMember(Value = "closed")]
        Closed = 4,
    }


    public enum StateOfTheAccountDashboardOnboardingPanelResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,

        [EnumMember(Value = "closed")]
        Closed = 4,
    }


    public enum StateOfTheOnboardingBillStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum SendModeOnInvoicesAttachmentsResCompanyOdooEnum
    {
        [EnumMember(Value = "no_send")]
        DoNotDigitalizeBills = 1,

        [EnumMember(Value = "manual_send")]
        DigitalizeBillsOnDemandOnly = 2,

        [EnumMember(Value = "auto_send")]
        DigitalizeAllBillsAutomatically = 3,
    }


    public enum IntervalUnitResCompanyOdooEnum
    {
        [EnumMember(Value = "manually")]
        Manually = 1,

        [EnumMember(Value = "daily")]
        Daily = 2,

        [EnumMember(Value = "weekly")]
        Weekly = 3,

        [EnumMember(Value = "monthly")]
        Monthly = 4,
    }


    public enum ServiceProviderResCompanyOdooEnum
    {
        [EnumMember(Value = "ecb")]
        EuropeanCentralBank = 1,

        [EnumMember(Value = "fta")]
        FederalTaxAdministrationSwitzerland = 2,

        [EnumMember(Value = "banxico")]
        MexicanBank = 3,

        [EnumMember(Value = "boc")]
        BankOfCanada = 4,

        [EnumMember(Value = "xe_com")]
        XeCom = 5,

        [EnumMember(Value = "bnr")]
        NationalBankOfRomania = 6,

        [EnumMember(Value = "mindicador")]
        ChileanMindicadorCl = 7,

        [EnumMember(Value = "bcrp")]
        BankOfPeru = 8,
    }


    public enum StateOfTheOnboardingPaymentAcquirerStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum SelectedOnboardingPaymentMethodResCompanyOdooEnum
    {
        [EnumMember(Value = "paypal")]
        Paypal = 1,

        [EnumMember(Value = "stripe")]
        Stripe = 2,

        [EnumMember(Value = "manual")]
        Manual = 3,

        [EnumMember(Value = "other")]
        Other = 4,
    }


    // Purchase Order Modification used when you want to purchase order editable after confirm
    public enum PurchaseOrderModificationResCompanyOdooEnum
    {
        [EnumMember(Value = "edit")]
        AllowToEditPurchaseOrders = 1,

        [EnumMember(Value = "lock")]
        ConfirmedPurchaseOrdersAreNotEditable = 2,
    }


    // Provide a double validation mechanism for purchases
    public enum LevelsOfApprovalsResCompanyOdooEnum
    {
        [EnumMember(Value = "one_step")]
        ConfirmPurchaseOrdersInOneStep = 1,

        [EnumMember(Value = "two_step")]
        Get2LevelsOfApprovalsToConfirmAPurchaseOrder = 2,
    }


    // Periodicity
    public enum DelayUnitsResCompanyOdooEnum
    {
        [EnumMember(Value = "year")]
        Annually = 1,

        [EnumMember(Value = "semester")]
        SemiAnnually = 2,

        [EnumMember(Value = "4_months")]
        Every4Months = 3,

        [EnumMember(Value = "trimester")]
        Quarterly = 4,

        [EnumMember(Value = "2_months")]
        Every2Months = 5,

        [EnumMember(Value = "monthly")]
        Monthly = 6,
    }


    public enum StateOfTheSaleOnboardingPanelResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,

        [EnumMember(Value = "closed")]
        Closed = 4,
    }


    public enum StateOfTheOnboardingConfirmationOrderStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum StateOfTheOnboardingSampleQuotationStepResCompanyOdooEnum
    {
        [EnumMember(Value = "not_done")]
        NotDone = 1,

        [EnumMember(Value = "just_done")]
        JustDone = 2,

        [EnumMember(Value = "done")]
        Done = 3,
    }


    public enum SaleOnboardingSelectedPaymentMethodResCompanyOdooEnum
    {
        [EnumMember(Value = "digital_signature")]
        SignOnline = 1,

        [EnumMember(Value = "paypal")]
        Paypal = 2,

        [EnumMember(Value = "stripe")]
        Stripe = 3,

        [EnumMember(Value = "other")]
        PayWithAnotherPaymentAcquirer = 4,

        [EnumMember(Value = "manual")]
        ManualPayment = 5,
    }

}