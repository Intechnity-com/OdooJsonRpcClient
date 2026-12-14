using System;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTable("res.partner")]
    public class ResPartnerOdooModel : IOdooModel
    {

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("display_name")]
        public string DisplayName { get; set; }

        [OdooProperty("date")]
        public DateTime? Date { get; set; }

        // res.partner.title
        [OdooProperty("title")]
        public long? Title { get; set; }

        // res.partner
        [OdooProperty("parent_id")]
        public long? ParentId { get; set; }

        [OdooProperty("parent_name")]
        public string ParentName { get; set; }

        // res.partner
        [OdooProperty("child_ids")]
        public long[] ChildIds { get; set; }

        [OdooProperty("ref")]
        public string Ref { get; set; }

        [OdooProperty("lang")]
        public LanguageResPartnerOdooEnum? Lang { get; set; }

        [OdooProperty("active_lang_count")]
        public int? ActiveLangCount { get; set; }

        [OdooProperty("tz")]
        public TimezoneResPartnerOdooEnum? Tz { get; set; }

        [OdooProperty("tz_offset")]
        public string TzOffset { get; set; }

        // res.users
        [OdooProperty("user_id")]
        public long? UserId { get; set; }

        [OdooProperty("vat")]
        public string Vat { get; set; }

        // res.partner
        [OdooProperty("same_vat_partner_id")]
        public long? SameVatPartnerId { get; set; }

        // res.partner.bank
        [OdooProperty("bank_ids")]
        public long[] BankIds { get; set; }

        [OdooProperty("website")]
        public string Website { get; set; }

        [OdooProperty("comment")]
        public string Comment { get; set; }

        // res.partner.category
        [OdooProperty("category_id")]
        public long[] CategoryId { get; set; }

        [OdooProperty("credit_limit")]
        public double? CreditLimit { get; set; }

        [OdooProperty("active")]
        public bool? Active { get; set; }

        [OdooProperty("employee")]
        public bool? Employee { get; set; }

        [OdooProperty("function")]
        public string Function { get; set; }

        [OdooProperty("type")]
        public AddressTypeResPartnerOdooEnum? Type { get; set; }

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

        // res.country
        [OdooProperty("country_id")]
        public long? CountryId { get; set; }

        [OdooProperty("partner_latitude")]
        public double? PartnerLatitude { get; set; }

        [OdooProperty("partner_longitude")]
        public double? PartnerLongitude { get; set; }

        [OdooProperty("email")]
        public string Email { get; set; }

        [OdooProperty("email_formatted")]
        public string EmailFormatted { get; set; }

        [OdooProperty("phone")]
        public string Phone { get; set; }

        [OdooProperty("mobile")]
        public string Mobile { get; set; }

        [OdooProperty("is_company")]
        public bool? IsCompany { get; set; }

        // res.partner.industry
        [OdooProperty("industry_id")]
        public long? IndustryId { get; set; }

        [OdooProperty("company_type")]
        public CompanyTypeResPartnerOdooEnum? CompanyType { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        [OdooProperty("color")]
        public int? Color { get; set; }

        // res.users
        [OdooProperty("user_ids")]
        public long[] UserIds { get; set; }

        [OdooProperty("partner_share")]
        public bool? PartnerShare { get; set; }

        [OdooProperty("contact_address")]
        public string ContactAddress { get; set; }

        // res.partner
        [OdooProperty("commercial_partner_id")]
        public long? CommercialPartnerId { get; set; }

        [OdooProperty("commercial_company_name")]
        public string CommercialCompanyName { get; set; }

        [OdooProperty("company_name")]
        public string CompanyName { get; set; }

        [OdooProperty("barcode")]
        public string Barcode { get; set; }

        // res.partner
        [OdooProperty("self")]
        public long? Self { get; set; }

        [OdooProperty("image_1920")]
        public string Image1920 { get; set; }

        [OdooProperty("image_1024")]
        public string Image1024 { get; set; }

        [OdooProperty("image_512")]
        public string Image512 { get; set; }

        [OdooProperty("image_256")]
        public string Image256 { get; set; }

        [OdooProperty("image_128")]
        public string Image128 { get; set; }

        [OdooProperty("id")]
        public long Id { get; set; }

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

        [OdooProperty("im_status")]
        public string ImStatus { get; set; }

        // mail.activity
        [OdooProperty("activity_ids")]
        public long[] ActivityIds { get; set; }

        [OdooProperty("activity_state")]
        public ActivityStateResPartnerOdooEnum? ActivityState { get; set; }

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
        public ActivityExceptionDecorationResPartnerOdooEnum? ActivityExceptionDecoration { get; set; }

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

        [OdooProperty("email_normalized")]
        public string EmailNormalized { get; set; }

        [OdooProperty("is_blacklisted")]
        public bool? IsBlacklisted { get; set; }

        [OdooProperty("message_bounce")]
        public int? MessageBounce { get; set; }

        // mail.channel
        [OdooProperty("channel_ids")]
        public long[] ChannelIds { get; set; }

        [OdooProperty("signup_token")]
        public string SignupToken { get; set; }

        [OdooProperty("signup_type")]
        public string SignupType { get; set; }

        [OdooProperty("signup_expiration")]
        public DateTime? SignupExpiration { get; set; }

        [OdooProperty("signup_valid")]
        public bool? SignupValid { get; set; }

        [OdooProperty("signup_url")]
        public string SignupUrl { get; set; }

        [OdooProperty("phone_sanitized")]
        public string PhoneSanitized { get; set; }

        [OdooProperty("phone_sanitized_blacklisted")]
        public bool? PhoneSanitizedBlacklisted { get; set; }

        [OdooProperty("phone_blacklisted")]
        public bool? PhoneBlacklisted { get; set; }

        [OdooProperty("mobile_blacklisted")]
        public bool? MobileBlacklisted { get; set; }

        // product.pricelist
        [OdooProperty("property_product_pricelist")]
        public long? PropertyProductPricelist { get; set; }

        // crm.team
        [OdooProperty("team_id")]
        public long? TeamId { get; set; }

        [OdooProperty("partner_gid")]
        public int? PartnerGid { get; set; }

        [OdooProperty("additional_info")]
        public string AdditionalInfo { get; set; }

        // mail.message
        [OdooProperty("website_message_ids")]
        public long[] WebsiteMessageIds { get; set; }

        [OdooProperty("message_has_sms_error")]
        public bool? MessageHasSmsError { get; set; }

        [OdooProperty("credit")]
        public decimal? Credit { get; set; }

        [OdooProperty("debit")]
        public decimal? Debit { get; set; }

        [OdooProperty("debit_limit")]
        public decimal? DebitLimit { get; set; }

        [OdooProperty("total_invoiced")]
        public decimal? TotalInvoiced { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        [OdooProperty("journal_item_count")]
        public int? JournalItemCount { get; set; }

        // account.account
        // required
        [OdooProperty("property_account_payable_id")]
        public long PropertyAccountPayableId { get; set; }

        // account.account
        // required
        [OdooProperty("property_account_receivable_id")]
        public long PropertyAccountReceivableId { get; set; }

        // account.fiscal.position
        [OdooProperty("property_account_position_id")]
        public long? PropertyAccountPositionId { get; set; }

        // account.payment.term
        [OdooProperty("property_payment_term_id")]
        public long? PropertyPaymentTermId { get; set; }

        // account.payment.term
        [OdooProperty("property_supplier_payment_term_id")]
        public long? PropertySupplierPaymentTermId { get; set; }

        // res.company
        [OdooProperty("ref_company_ids")]
        public long[] RefCompanyIds { get; set; }

        [OdooProperty("has_unreconciled_entries")]
        public bool? HasUnreconciledEntries { get; set; }

        [OdooProperty("last_time_entries_checked")]
        public DateTime? LastTimeEntriesChecked { get; set; }

        // account.move
        [OdooProperty("invoice_ids")]
        public long[] InvoiceIds { get; set; }

        // account.analytic.account
        [OdooProperty("contract_ids")]
        public long[] ContractIds { get; set; }

        [OdooProperty("bank_account_count")]
        public int? BankAccountCount { get; set; }

        [OdooProperty("trust")]
        public DegreeOfTrustYouHaveInThisDebtorResPartnerOdooEnum? Trust { get; set; }

        [OdooProperty("invoice_warn")]
        public InvoiceResPartnerOdooEnum? InvoiceWarn { get; set; }

        [OdooProperty("invoice_warn_msg")]
        public string InvoiceWarnMsg { get; set; }

        [OdooProperty("supplier_rank")]
        public int? SupplierRank { get; set; }

        [OdooProperty("customer_rank")]
        public int? CustomerRank { get; set; }

        // stock.location
        [OdooProperty("property_stock_customer")]
        public long? PropertyStockCustomer { get; set; }

        // stock.location
        [OdooProperty("property_stock_supplier")]
        public long? PropertyStockSupplier { get; set; }

        [OdooProperty("picking_warn")]
        public StockPickingResPartnerOdooEnum? PickingWarn { get; set; }

        [OdooProperty("picking_warn_msg")]
        public string PickingWarnMsg { get; set; }

        // payment.token
        [OdooProperty("payment_token_ids")]
        public long[] PaymentTokenIds { get; set; }

        [OdooProperty("payment_token_count")]
        public int? PaymentTokenCount { get; set; }

        // res.currency
        [OdooProperty("property_purchase_currency_id")]
        public long? PropertyPurchaseCurrencyId { get; set; }

        [OdooProperty("purchase_order_count")]
        public int? PurchaseOrderCount { get; set; }

        [OdooProperty("supplier_invoice_count")]
        public int? SupplierInvoiceCount { get; set; }

        [OdooProperty("purchase_warn")]
        public PurchaseOrderResPartnerOdooEnum? PurchaseWarn { get; set; }

        [OdooProperty("purchase_warn_msg")]
        public string PurchaseWarnMsg { get; set; }

        [OdooProperty("receipt_reminder_email")]
        public bool? ReceiptReminderEmail { get; set; }

        [OdooProperty("reminder_date_before_receipt")]
        public int? ReminderDateBeforeReceipt { get; set; }

        // purchase.order.line
        [OdooProperty("purchase_line_ids")]
        public long[] PurchaseLineIds { get; set; }

        [OdooProperty("on_time_rate")]
        public double? OnTimeRate { get; set; }

        [OdooProperty("sale_order_count")]
        public int? SaleOrderCount { get; set; }

        // sale.order
        [OdooProperty("sale_order_ids")]
        public long[] SaleOrderIds { get; set; }

        [OdooProperty("sale_warn")]
        public SalesWarningsResPartnerOdooEnum? SaleWarn { get; set; }

        [OdooProperty("sale_warn_msg")]
        public string SaleWarnMsg { get; set; }
    }


    // All the emails and documents sent to this contact will be translated in this language.
    public enum LanguageResPartnerOdooEnum
    {
        [OdooEnum("en_US")]
        EnglishUS = 1,
    }


    // When printing documents and exporting/importing data, time values are computed according to this timezone.
    // If the timezone is not set, UTC (Coordinated Universal Time) is used.
    // Anywhere else, time values are computed according to the time offset of your web client.
    public enum TimezoneResPartnerOdooEnum
    {
        [OdooEnum("Africa/Abidjan")]
        AfricaAbidjan = 1,

        [OdooEnum("Africa/Accra")]
        AfricaAccra = 2,

        [OdooEnum("Africa/Addis_Ababa")]
        AfricaAddisAbaba = 3,

        [OdooEnum("Africa/Algiers")]
        AfricaAlgiers = 4,

        [OdooEnum("Africa/Asmara")]
        AfricaAsmara = 5,

        [OdooEnum("Africa/Asmera")]
        AfricaAsmera = 6,

        [OdooEnum("Africa/Bamako")]
        AfricaBamako = 7,

        [OdooEnum("Africa/Bangui")]
        AfricaBangui = 8,

        [OdooEnum("Africa/Banjul")]
        AfricaBanjul = 9,

        [OdooEnum("Africa/Bissau")]
        AfricaBissau = 10,

        [OdooEnum("Africa/Blantyre")]
        AfricaBlantyre = 11,

        [OdooEnum("Africa/Brazzaville")]
        AfricaBrazzaville = 12,

        [OdooEnum("Africa/Bujumbura")]
        AfricaBujumbura = 13,

        [OdooEnum("Africa/Cairo")]
        AfricaCairo = 14,

        [OdooEnum("Africa/Casablanca")]
        AfricaCasablanca = 15,

        [OdooEnum("Africa/Ceuta")]
        AfricaCeuta = 16,

        [OdooEnum("Africa/Conakry")]
        AfricaConakry = 17,

        [OdooEnum("Africa/Dakar")]
        AfricaDakar = 18,

        [OdooEnum("Africa/Dar_es_Salaam")]
        AfricaDarEsSalaam = 19,

        [OdooEnum("Africa/Djibouti")]
        AfricaDjibouti = 20,

        [OdooEnum("Africa/Douala")]
        AfricaDouala = 21,

        [OdooEnum("Africa/El_Aaiun")]
        AfricaElAaiun = 22,

        [OdooEnum("Africa/Freetown")]
        AfricaFreetown = 23,

        [OdooEnum("Africa/Gaborone")]
        AfricaGaborone = 24,

        [OdooEnum("Africa/Harare")]
        AfricaHarare = 25,

        [OdooEnum("Africa/Johannesburg")]
        AfricaJohannesburg = 26,

        [OdooEnum("Africa/Juba")]
        AfricaJuba = 27,

        [OdooEnum("Africa/Kampala")]
        AfricaKampala = 28,

        [OdooEnum("Africa/Khartoum")]
        AfricaKhartoum = 29,

        [OdooEnum("Africa/Kigali")]
        AfricaKigali = 30,

        [OdooEnum("Africa/Kinshasa")]
        AfricaKinshasa = 31,

        [OdooEnum("Africa/Lagos")]
        AfricaLagos = 32,

        [OdooEnum("Africa/Libreville")]
        AfricaLibreville = 33,

        [OdooEnum("Africa/Lome")]
        AfricaLome = 34,

        [OdooEnum("Africa/Luanda")]
        AfricaLuanda = 35,

        [OdooEnum("Africa/Lubumbashi")]
        AfricaLubumbashi = 36,

        [OdooEnum("Africa/Lusaka")]
        AfricaLusaka = 37,

        [OdooEnum("Africa/Malabo")]
        AfricaMalabo = 38,

        [OdooEnum("Africa/Maputo")]
        AfricaMaputo = 39,

        [OdooEnum("Africa/Maseru")]
        AfricaMaseru = 40,

        [OdooEnum("Africa/Mbabane")]
        AfricaMbabane = 41,

        [OdooEnum("Africa/Mogadishu")]
        AfricaMogadishu = 42,

        [OdooEnum("Africa/Monrovia")]
        AfricaMonrovia = 43,

        [OdooEnum("Africa/Nairobi")]
        AfricaNairobi = 44,

        [OdooEnum("Africa/Ndjamena")]
        AfricaNdjamena = 45,

        [OdooEnum("Africa/Niamey")]
        AfricaNiamey = 46,

        [OdooEnum("Africa/Nouakchott")]
        AfricaNouakchott = 47,

        [OdooEnum("Africa/Ouagadougou")]
        AfricaOuagadougou = 48,

        [OdooEnum("Africa/Porto-Novo")]
        AfricaPortoNovo = 49,

        [OdooEnum("Africa/Sao_Tome")]
        AfricaSaoTome = 50,

        [OdooEnum("Africa/Timbuktu")]
        AfricaTimbuktu = 51,

        [OdooEnum("Africa/Tripoli")]
        AfricaTripoli = 52,

        [OdooEnum("Africa/Tunis")]
        AfricaTunis = 53,

        [OdooEnum("Africa/Windhoek")]
        AfricaWindhoek = 54,

        [OdooEnum("America/Adak")]
        AmericaAdak = 55,

        [OdooEnum("America/Anchorage")]
        AmericaAnchorage = 56,

        [OdooEnum("America/Anguilla")]
        AmericaAnguilla = 57,

        [OdooEnum("America/Antigua")]
        AmericaAntigua = 58,

        [OdooEnum("America/Araguaina")]
        AmericaAraguaina = 59,

        [OdooEnum("America/Argentina/Buenos_Aires")]
        AmericaArgentinaBuenosAires = 60,

        [OdooEnum("America/Argentina/Catamarca")]
        AmericaArgentinaCatamarca = 61,

        [OdooEnum("America/Argentina/ComodRivadavia")]
        AmericaArgentinaComodrivadavia = 62,

        [OdooEnum("America/Argentina/Cordoba")]
        AmericaArgentinaCordoba = 63,

        [OdooEnum("America/Argentina/Jujuy")]
        AmericaArgentinaJujuy = 64,

        [OdooEnum("America/Argentina/La_Rioja")]
        AmericaArgentinaLaRioja = 65,

        [OdooEnum("America/Argentina/Mendoza")]
        AmericaArgentinaMendoza = 66,

        [OdooEnum("America/Argentina/Rio_Gallegos")]
        AmericaArgentinaRioGallegos = 67,

        [OdooEnum("America/Argentina/Salta")]
        AmericaArgentinaSalta = 68,

        [OdooEnum("America/Argentina/San_Juan")]
        AmericaArgentinaSanJuan = 69,

        [OdooEnum("America/Argentina/San_Luis")]
        AmericaArgentinaSanLuis = 70,

        [OdooEnum("America/Argentina/Tucuman")]
        AmericaArgentinaTucuman = 71,

        [OdooEnum("America/Argentina/Ushuaia")]
        AmericaArgentinaUshuaia = 72,

        [OdooEnum("America/Aruba")]
        AmericaAruba = 73,

        [OdooEnum("America/Asuncion")]
        AmericaAsuncion = 74,

        [OdooEnum("America/Atikokan")]
        AmericaAtikokan = 75,

        [OdooEnum("America/Atka")]
        AmericaAtka = 76,

        [OdooEnum("America/Bahia")]
        AmericaBahia = 77,

        [OdooEnum("America/Bahia_Banderas")]
        AmericaBahiaBanderas = 78,

        [OdooEnum("America/Barbados")]
        AmericaBarbados = 79,

        [OdooEnum("America/Belem")]
        AmericaBelem = 80,

        [OdooEnum("America/Belize")]
        AmericaBelize = 81,

        [OdooEnum("America/Blanc-Sablon")]
        AmericaBlancSablon = 82,

        [OdooEnum("America/Boa_Vista")]
        AmericaBoaVista = 83,

        [OdooEnum("America/Bogota")]
        AmericaBogota = 84,

        [OdooEnum("America/Boise")]
        AmericaBoise = 85,

        [OdooEnum("America/Buenos_Aires")]
        AmericaBuenosAires = 86,

        [OdooEnum("America/Cambridge_Bay")]
        AmericaCambridgeBay = 87,

        [OdooEnum("America/Campo_Grande")]
        AmericaCampoGrande = 88,

        [OdooEnum("America/Cancun")]
        AmericaCancun = 89,

        [OdooEnum("America/Caracas")]
        AmericaCaracas = 90,

        [OdooEnum("America/Catamarca")]
        AmericaCatamarca = 91,

        [OdooEnum("America/Cayenne")]
        AmericaCayenne = 92,

        [OdooEnum("America/Cayman")]
        AmericaCayman = 93,

        [OdooEnum("America/Chicago")]
        AmericaChicago = 94,

        [OdooEnum("America/Chihuahua")]
        AmericaChihuahua = 95,

        [OdooEnum("America/Coral_Harbour")]
        AmericaCoralHarbour = 96,

        [OdooEnum("America/Cordoba")]
        AmericaCordoba = 97,

        [OdooEnum("America/Costa_Rica")]
        AmericaCostaRica = 98,

        [OdooEnum("America/Creston")]
        AmericaCreston = 99,

        [OdooEnum("America/Cuiaba")]
        AmericaCuiaba = 100,

        [OdooEnum("America/Curacao")]
        AmericaCuracao = 101,

        [OdooEnum("America/Danmarkshavn")]
        AmericaDanmarkshavn = 102,

        [OdooEnum("America/Dawson")]
        AmericaDawson = 103,

        [OdooEnum("America/Dawson_Creek")]
        AmericaDawsonCreek = 104,

        [OdooEnum("America/Denver")]
        AmericaDenver = 105,

        [OdooEnum("America/Detroit")]
        AmericaDetroit = 106,

        [OdooEnum("America/Dominica")]
        AmericaDominica = 107,

        [OdooEnum("America/Edmonton")]
        AmericaEdmonton = 108,

        [OdooEnum("America/Eirunepe")]
        AmericaEirunepe = 109,

        [OdooEnum("America/El_Salvador")]
        AmericaElSalvador = 110,

        [OdooEnum("America/Ensenada")]
        AmericaEnsenada = 111,

        [OdooEnum("America/Fort_Nelson")]
        AmericaFortNelson = 112,

        [OdooEnum("America/Fort_Wayne")]
        AmericaFortWayne = 113,

        [OdooEnum("America/Fortaleza")]
        AmericaFortaleza = 114,

        [OdooEnum("America/Glace_Bay")]
        AmericaGlaceBay = 115,

        [OdooEnum("America/Godthab")]
        AmericaGodthab = 116,

        [OdooEnum("America/Goose_Bay")]
        AmericaGooseBay = 117,

        [OdooEnum("America/Grand_Turk")]
        AmericaGrandTurk = 118,

        [OdooEnum("America/Grenada")]
        AmericaGrenada = 119,

        [OdooEnum("America/Guadeloupe")]
        AmericaGuadeloupe = 120,

        [OdooEnum("America/Guatemala")]
        AmericaGuatemala = 121,

        [OdooEnum("America/Guayaquil")]
        AmericaGuayaquil = 122,

        [OdooEnum("America/Guyana")]
        AmericaGuyana = 123,

        [OdooEnum("America/Halifax")]
        AmericaHalifax = 124,

        [OdooEnum("America/Havana")]
        AmericaHavana = 125,

        [OdooEnum("America/Hermosillo")]
        AmericaHermosillo = 126,

        [OdooEnum("America/Indiana/Indianapolis")]
        AmericaIndianaIndianapolis = 127,

        [OdooEnum("America/Indiana/Knox")]
        AmericaIndianaKnox = 128,

        [OdooEnum("America/Indiana/Marengo")]
        AmericaIndianaMarengo = 129,

        [OdooEnum("America/Indiana/Petersburg")]
        AmericaIndianaPetersburg = 130,

        [OdooEnum("America/Indiana/Tell_City")]
        AmericaIndianaTellCity = 131,

        [OdooEnum("America/Indiana/Vevay")]
        AmericaIndianaVevay = 132,

        [OdooEnum("America/Indiana/Vincennes")]
        AmericaIndianaVincennes = 133,

        [OdooEnum("America/Indiana/Winamac")]
        AmericaIndianaWinamac = 134,

        [OdooEnum("America/Indianapolis")]
        AmericaIndianapolis = 135,

        [OdooEnum("America/Inuvik")]
        AmericaInuvik = 136,

        [OdooEnum("America/Iqaluit")]
        AmericaIqaluit = 137,

        [OdooEnum("America/Jamaica")]
        AmericaJamaica = 138,

        [OdooEnum("America/Jujuy")]
        AmericaJujuy = 139,

        [OdooEnum("America/Juneau")]
        AmericaJuneau = 140,

        [OdooEnum("America/Kentucky/Louisville")]
        AmericaKentuckyLouisville = 141,

        [OdooEnum("America/Kentucky/Monticello")]
        AmericaKentuckyMonticello = 142,

        [OdooEnum("America/Knox_IN")]
        AmericaKnoxIN = 143,

        [OdooEnum("America/Kralendijk")]
        AmericaKralendijk = 144,

        [OdooEnum("America/La_Paz")]
        AmericaLaPaz = 145,

        [OdooEnum("America/Lima")]
        AmericaLima = 146,

        [OdooEnum("America/Los_Angeles")]
        AmericaLosAngeles = 147,

        [OdooEnum("America/Louisville")]
        AmericaLouisville = 148,

        [OdooEnum("America/Lower_Princes")]
        AmericaLowerPrinces = 149,

        [OdooEnum("America/Maceio")]
        AmericaMaceio = 150,

        [OdooEnum("America/Managua")]
        AmericaManagua = 151,

        [OdooEnum("America/Manaus")]
        AmericaManaus = 152,

        [OdooEnum("America/Marigot")]
        AmericaMarigot = 153,

        [OdooEnum("America/Martinique")]
        AmericaMartinique = 154,

        [OdooEnum("America/Matamoros")]
        AmericaMatamoros = 155,

        [OdooEnum("America/Mazatlan")]
        AmericaMazatlan = 156,

        [OdooEnum("America/Mendoza")]
        AmericaMendoza = 157,

        [OdooEnum("America/Menominee")]
        AmericaMenominee = 158,

        [OdooEnum("America/Merida")]
        AmericaMerida = 159,

        [OdooEnum("America/Metlakatla")]
        AmericaMetlakatla = 160,

        [OdooEnum("America/Mexico_City")]
        AmericaMexicoCity = 161,

        [OdooEnum("America/Miquelon")]
        AmericaMiquelon = 162,

        [OdooEnum("America/Moncton")]
        AmericaMoncton = 163,

        [OdooEnum("America/Monterrey")]
        AmericaMonterrey = 164,

        [OdooEnum("America/Montevideo")]
        AmericaMontevideo = 165,

        [OdooEnum("America/Montreal")]
        AmericaMontreal = 166,

        [OdooEnum("America/Montserrat")]
        AmericaMontserrat = 167,

        [OdooEnum("America/Nassau")]
        AmericaNassau = 168,

        [OdooEnum("America/New_York")]
        AmericaNewYork = 169,

        [OdooEnum("America/Nipigon")]
        AmericaNipigon = 170,

        [OdooEnum("America/Nome")]
        AmericaNome = 171,

        [OdooEnum("America/Noronha")]
        AmericaNoronha = 172,

        [OdooEnum("America/North_Dakota/Beulah")]
        AmericaNorthDakotaBeulah = 173,

        [OdooEnum("America/North_Dakota/Center")]
        AmericaNorthDakotaCenter = 174,

        [OdooEnum("America/North_Dakota/New_Salem")]
        AmericaNorthDakotaNewSalem = 175,

        [OdooEnum("America/Ojinaga")]
        AmericaOjinaga = 176,

        [OdooEnum("America/Panama")]
        AmericaPanama = 177,

        [OdooEnum("America/Pangnirtung")]
        AmericaPangnirtung = 178,

        [OdooEnum("America/Paramaribo")]
        AmericaParamaribo = 179,

        [OdooEnum("America/Phoenix")]
        AmericaPhoenix = 180,

        [OdooEnum("America/Port-au-Prince")]
        AmericaPortAuPrince = 181,

        [OdooEnum("America/Port_of_Spain")]
        AmericaPortOfSpain = 182,

        [OdooEnum("America/Porto_Acre")]
        AmericaPortoAcre = 183,

        [OdooEnum("America/Porto_Velho")]
        AmericaPortoVelho = 184,

        [OdooEnum("America/Puerto_Rico")]
        AmericaPuertoRico = 185,

        [OdooEnum("America/Punta_Arenas")]
        AmericaPuntaArenas = 186,

        [OdooEnum("America/Rainy_River")]
        AmericaRainyRiver = 187,

        [OdooEnum("America/Rankin_Inlet")]
        AmericaRankinInlet = 188,

        [OdooEnum("America/Recife")]
        AmericaRecife = 189,

        [OdooEnum("America/Regina")]
        AmericaRegina = 190,

        [OdooEnum("America/Resolute")]
        AmericaResolute = 191,

        [OdooEnum("America/Rio_Branco")]
        AmericaRioBranco = 192,

        [OdooEnum("America/Rosario")]
        AmericaRosario = 193,

        [OdooEnum("America/Santa_Isabel")]
        AmericaSantaIsabel = 194,

        [OdooEnum("America/Santarem")]
        AmericaSantarem = 195,

        [OdooEnum("America/Santiago")]
        AmericaSantiago = 196,

        [OdooEnum("America/Santo_Domingo")]
        AmericaSantoDomingo = 197,

        [OdooEnum("America/Sao_Paulo")]
        AmericaSaoPaulo = 198,

        [OdooEnum("America/Scoresbysund")]
        AmericaScoresbysund = 199,

        [OdooEnum("America/Shiprock")]
        AmericaShiprock = 200,

        [OdooEnum("America/Sitka")]
        AmericaSitka = 201,

        [OdooEnum("America/St_Barthelemy")]
        AmericaStBarthelemy = 202,

        [OdooEnum("America/St_Johns")]
        AmericaStJohns = 203,

        [OdooEnum("America/St_Kitts")]
        AmericaStKitts = 204,

        [OdooEnum("America/St_Lucia")]
        AmericaStLucia = 205,

        [OdooEnum("America/St_Thomas")]
        AmericaStThomas = 206,

        [OdooEnum("America/St_Vincent")]
        AmericaStVincent = 207,

        [OdooEnum("America/Swift_Current")]
        AmericaSwiftCurrent = 208,

        [OdooEnum("America/Tegucigalpa")]
        AmericaTegucigalpa = 209,

        [OdooEnum("America/Thule")]
        AmericaThule = 210,

        [OdooEnum("America/Thunder_Bay")]
        AmericaThunderBay = 211,

        [OdooEnum("America/Tijuana")]
        AmericaTijuana = 212,

        [OdooEnum("America/Toronto")]
        AmericaToronto = 213,

        [OdooEnum("America/Tortola")]
        AmericaTortola = 214,

        [OdooEnum("America/Vancouver")]
        AmericaVancouver = 215,

        [OdooEnum("America/Virgin")]
        AmericaVirgin = 216,

        [OdooEnum("America/Whitehorse")]
        AmericaWhitehorse = 217,

        [OdooEnum("America/Winnipeg")]
        AmericaWinnipeg = 218,

        [OdooEnum("America/Yakutat")]
        AmericaYakutat = 219,

        [OdooEnum("America/Yellowknife")]
        AmericaYellowknife = 220,

        [OdooEnum("Antarctica/Casey")]
        AntarcticaCasey = 221,

        [OdooEnum("Antarctica/Davis")]
        AntarcticaDavis = 222,

        [OdooEnum("Antarctica/DumontDUrville")]
        AntarcticaDumontdurville = 223,

        [OdooEnum("Antarctica/Macquarie")]
        AntarcticaMacquarie = 224,

        [OdooEnum("Antarctica/Mawson")]
        AntarcticaMawson = 225,

        [OdooEnum("Antarctica/McMurdo")]
        AntarcticaMcmurdo = 226,

        [OdooEnum("Antarctica/Palmer")]
        AntarcticaPalmer = 227,

        [OdooEnum("Antarctica/Rothera")]
        AntarcticaRothera = 228,

        [OdooEnum("Antarctica/South_Pole")]
        AntarcticaSouthPole = 229,

        [OdooEnum("Antarctica/Syowa")]
        AntarcticaSyowa = 230,

        [OdooEnum("Antarctica/Troll")]
        AntarcticaTroll = 231,

        [OdooEnum("Antarctica/Vostok")]
        AntarcticaVostok = 232,

        [OdooEnum("Arctic/Longyearbyen")]
        ArcticLongyearbyen = 233,

        [OdooEnum("Asia/Aden")]
        AsiaAden = 234,

        [OdooEnum("Asia/Almaty")]
        AsiaAlmaty = 235,

        [OdooEnum("Asia/Amman")]
        AsiaAmman = 236,

        [OdooEnum("Asia/Anadyr")]
        AsiaAnadyr = 237,

        [OdooEnum("Asia/Aqtau")]
        AsiaAqtau = 238,

        [OdooEnum("Asia/Aqtobe")]
        AsiaAqtobe = 239,

        [OdooEnum("Asia/Ashgabat")]
        AsiaAshgabat = 240,

        [OdooEnum("Asia/Ashkhabad")]
        AsiaAshkhabad = 241,

        [OdooEnum("Asia/Atyrau")]
        AsiaAtyrau = 242,

        [OdooEnum("Asia/Baghdad")]
        AsiaBaghdad = 243,

        [OdooEnum("Asia/Bahrain")]
        AsiaBahrain = 244,

        [OdooEnum("Asia/Baku")]
        AsiaBaku = 245,

        [OdooEnum("Asia/Bangkok")]
        AsiaBangkok = 246,

        [OdooEnum("Asia/Barnaul")]
        AsiaBarnaul = 247,

        [OdooEnum("Asia/Beirut")]
        AsiaBeirut = 248,

        [OdooEnum("Asia/Bishkek")]
        AsiaBishkek = 249,

        [OdooEnum("Asia/Brunei")]
        AsiaBrunei = 250,

        [OdooEnum("Asia/Calcutta")]
        AsiaCalcutta = 251,

        [OdooEnum("Asia/Chita")]
        AsiaChita = 252,

        [OdooEnum("Asia/Choibalsan")]
        AsiaChoibalsan = 253,

        [OdooEnum("Asia/Chongqing")]
        AsiaChongqing = 254,

        [OdooEnum("Asia/Chungking")]
        AsiaChungking = 255,

        [OdooEnum("Asia/Colombo")]
        AsiaColombo = 256,

        [OdooEnum("Asia/Dacca")]
        AsiaDacca = 257,

        [OdooEnum("Asia/Damascus")]
        AsiaDamascus = 258,

        [OdooEnum("Asia/Dhaka")]
        AsiaDhaka = 259,

        [OdooEnum("Asia/Dili")]
        AsiaDili = 260,

        [OdooEnum("Asia/Dubai")]
        AsiaDubai = 261,

        [OdooEnum("Asia/Dushanbe")]
        AsiaDushanbe = 262,

        [OdooEnum("Asia/Famagusta")]
        AsiaFamagusta = 263,

        [OdooEnum("Asia/Gaza")]
        AsiaGaza = 264,

        [OdooEnum("Asia/Harbin")]
        AsiaHarbin = 265,

        [OdooEnum("Asia/Hebron")]
        AsiaHebron = 266,

        [OdooEnum("Asia/Ho_Chi_Minh")]
        AsiaHoChiMinh = 267,

        [OdooEnum("Asia/Hong_Kong")]
        AsiaHongKong = 268,

        [OdooEnum("Asia/Hovd")]
        AsiaHovd = 269,

        [OdooEnum("Asia/Irkutsk")]
        AsiaIrkutsk = 270,

        [OdooEnum("Asia/Istanbul")]
        AsiaIstanbul = 271,

        [OdooEnum("Asia/Jakarta")]
        AsiaJakarta = 272,

        [OdooEnum("Asia/Jayapura")]
        AsiaJayapura = 273,

        [OdooEnum("Asia/Jerusalem")]
        AsiaJerusalem = 274,

        [OdooEnum("Asia/Kabul")]
        AsiaKabul = 275,

        [OdooEnum("Asia/Kamchatka")]
        AsiaKamchatka = 276,

        [OdooEnum("Asia/Karachi")]
        AsiaKarachi = 277,

        [OdooEnum("Asia/Kashgar")]
        AsiaKashgar = 278,

        [OdooEnum("Asia/Kathmandu")]
        AsiaKathmandu = 279,

        [OdooEnum("Asia/Katmandu")]
        AsiaKatmandu = 280,

        [OdooEnum("Asia/Khandyga")]
        AsiaKhandyga = 281,

        [OdooEnum("Asia/Kolkata")]
        AsiaKolkata = 282,

        [OdooEnum("Asia/Krasnoyarsk")]
        AsiaKrasnoyarsk = 283,

        [OdooEnum("Asia/Kuala_Lumpur")]
        AsiaKualaLumpur = 284,

        [OdooEnum("Asia/Kuching")]
        AsiaKuching = 285,

        [OdooEnum("Asia/Kuwait")]
        AsiaKuwait = 286,

        [OdooEnum("Asia/Macao")]
        AsiaMacao = 287,

        [OdooEnum("Asia/Macau")]
        AsiaMacau = 288,

        [OdooEnum("Asia/Magadan")]
        AsiaMagadan = 289,

        [OdooEnum("Asia/Makassar")]
        AsiaMakassar = 290,

        [OdooEnum("Asia/Manila")]
        AsiaManila = 291,

        [OdooEnum("Asia/Muscat")]
        AsiaMuscat = 292,

        [OdooEnum("Asia/Nicosia")]
        AsiaNicosia = 293,

        [OdooEnum("Asia/Novokuznetsk")]
        AsiaNovokuznetsk = 294,

        [OdooEnum("Asia/Novosibirsk")]
        AsiaNovosibirsk = 295,

        [OdooEnum("Asia/Omsk")]
        AsiaOmsk = 296,

        [OdooEnum("Asia/Oral")]
        AsiaOral = 297,

        [OdooEnum("Asia/Phnom_Penh")]
        AsiaPhnomPenh = 298,

        [OdooEnum("Asia/Pontianak")]
        AsiaPontianak = 299,

        [OdooEnum("Asia/Pyongyang")]
        AsiaPyongyang = 300,

        [OdooEnum("Asia/Qatar")]
        AsiaQatar = 301,

        [OdooEnum("Asia/Qostanay")]
        AsiaQostanay = 302,

        [OdooEnum("Asia/Qyzylorda")]
        AsiaQyzylorda = 303,

        [OdooEnum("Asia/Rangoon")]
        AsiaRangoon = 304,

        [OdooEnum("Asia/Riyadh")]
        AsiaRiyadh = 305,

        [OdooEnum("Asia/Saigon")]
        AsiaSaigon = 306,

        [OdooEnum("Asia/Sakhalin")]
        AsiaSakhalin = 307,

        [OdooEnum("Asia/Samarkand")]
        AsiaSamarkand = 308,

        [OdooEnum("Asia/Seoul")]
        AsiaSeoul = 309,

        [OdooEnum("Asia/Shanghai")]
        AsiaShanghai = 310,

        [OdooEnum("Asia/Singapore")]
        AsiaSingapore = 311,

        [OdooEnum("Asia/Srednekolymsk")]
        AsiaSrednekolymsk = 312,

        [OdooEnum("Asia/Taipei")]
        AsiaTaipei = 313,

        [OdooEnum("Asia/Tashkent")]
        AsiaTashkent = 314,

        [OdooEnum("Asia/Tbilisi")]
        AsiaTbilisi = 315,

        [OdooEnum("Asia/Tehran")]
        AsiaTehran = 316,

        [OdooEnum("Asia/Tel_Aviv")]
        AsiaTelAviv = 317,

        [OdooEnum("Asia/Thimbu")]
        AsiaThimbu = 318,

        [OdooEnum("Asia/Thimphu")]
        AsiaThimphu = 319,

        [OdooEnum("Asia/Tokyo")]
        AsiaTokyo = 320,

        [OdooEnum("Asia/Tomsk")]
        AsiaTomsk = 321,

        [OdooEnum("Asia/Ujung_Pandang")]
        AsiaUjungPandang = 322,

        [OdooEnum("Asia/Ulaanbaatar")]
        AsiaUlaanbaatar = 323,

        [OdooEnum("Asia/Ulan_Bator")]
        AsiaUlanBator = 324,

        [OdooEnum("Asia/Urumqi")]
        AsiaUrumqi = 325,

        [OdooEnum("Asia/Ust-Nera")]
        AsiaUstNera = 326,

        [OdooEnum("Asia/Vientiane")]
        AsiaVientiane = 327,

        [OdooEnum("Asia/Vladivostok")]
        AsiaVladivostok = 328,

        [OdooEnum("Asia/Yakutsk")]
        AsiaYakutsk = 329,

        [OdooEnum("Asia/Yangon")]
        AsiaYangon = 330,

        [OdooEnum("Asia/Yekaterinburg")]
        AsiaYekaterinburg = 331,

        [OdooEnum("Asia/Yerevan")]
        AsiaYerevan = 332,

        [OdooEnum("Atlantic/Azores")]
        AtlanticAzores = 333,

        [OdooEnum("Atlantic/Bermuda")]
        AtlanticBermuda = 334,

        [OdooEnum("Atlantic/Canary")]
        AtlanticCanary = 335,

        [OdooEnum("Atlantic/Cape_Verde")]
        AtlanticCapeVerde = 336,

        [OdooEnum("Atlantic/Faeroe")]
        AtlanticFaeroe = 337,

        [OdooEnum("Atlantic/Faroe")]
        AtlanticFaroe = 338,

        [OdooEnum("Atlantic/Jan_Mayen")]
        AtlanticJanMayen = 339,

        [OdooEnum("Atlantic/Madeira")]
        AtlanticMadeira = 340,

        [OdooEnum("Atlantic/Reykjavik")]
        AtlanticReykjavik = 341,

        [OdooEnum("Atlantic/South_Georgia")]
        AtlanticSouthGeorgia = 342,

        [OdooEnum("Atlantic/St_Helena")]
        AtlanticStHelena = 343,

        [OdooEnum("Atlantic/Stanley")]
        AtlanticStanley = 344,

        [OdooEnum("Australia/ACT")]
        AustraliaACT = 345,

        [OdooEnum("Australia/Adelaide")]
        AustraliaAdelaide = 346,

        [OdooEnum("Australia/Brisbane")]
        AustraliaBrisbane = 347,

        [OdooEnum("Australia/Broken_Hill")]
        AustraliaBrokenHill = 348,

        [OdooEnum("Australia/Canberra")]
        AustraliaCanberra = 349,

        [OdooEnum("Australia/Currie")]
        AustraliaCurrie = 350,

        [OdooEnum("Australia/Darwin")]
        AustraliaDarwin = 351,

        [OdooEnum("Australia/Eucla")]
        AustraliaEucla = 352,

        [OdooEnum("Australia/Hobart")]
        AustraliaHobart = 353,

        [OdooEnum("Australia/LHI")]
        AustraliaLHI = 354,

        [OdooEnum("Australia/Lindeman")]
        AustraliaLindeman = 355,

        [OdooEnum("Australia/Lord_Howe")]
        AustraliaLordHowe = 356,

        [OdooEnum("Australia/Melbourne")]
        AustraliaMelbourne = 357,

        [OdooEnum("Australia/NSW")]
        AustraliaNSW = 358,

        [OdooEnum("Australia/North")]
        AustraliaNorth = 359,

        [OdooEnum("Australia/Perth")]
        AustraliaPerth = 360,

        [OdooEnum("Australia/Queensland")]
        AustraliaQueensland = 361,

        [OdooEnum("Australia/South")]
        AustraliaSouth = 362,

        [OdooEnum("Australia/Sydney")]
        AustraliaSydney = 363,

        [OdooEnum("Australia/Tasmania")]
        AustraliaTasmania = 364,

        [OdooEnum("Australia/Victoria")]
        AustraliaVictoria = 365,

        [OdooEnum("Australia/West")]
        AustraliaWest = 366,

        [OdooEnum("Australia/Yancowinna")]
        AustraliaYancowinna = 367,

        [OdooEnum("Brazil/Acre")]
        BrazilAcre = 368,

        [OdooEnum("Brazil/DeNoronha")]
        BrazilDenoronha = 369,

        [OdooEnum("Brazil/East")]
        BrazilEast = 370,

        [OdooEnum("Brazil/West")]
        BrazilWest = 371,

        [OdooEnum("CET")]
        CET = 372,

        [OdooEnum("CST6CDT")]
        CST6CDT = 373,

        [OdooEnum("Canada/Atlantic")]
        CanadaAtlantic = 374,

        [OdooEnum("Canada/Central")]
        CanadaCentral = 375,

        [OdooEnum("Canada/Eastern")]
        CanadaEastern = 376,

        [OdooEnum("Canada/Mountain")]
        CanadaMountain = 377,

        [OdooEnum("Canada/Newfoundland")]
        CanadaNewfoundland = 378,

        [OdooEnum("Canada/Pacific")]
        CanadaPacific = 379,

        [OdooEnum("Canada/Saskatchewan")]
        CanadaSaskatchewan = 380,

        [OdooEnum("Canada/Yukon")]
        CanadaYukon = 381,

        [OdooEnum("Chile/Continental")]
        ChileContinental = 382,

        [OdooEnum("Chile/EasterIsland")]
        ChileEasterisland = 383,

        [OdooEnum("Cuba")]
        Cuba = 384,

        [OdooEnum("EET")]
        EET = 385,

        [OdooEnum("EST")]
        EST = 386,

        [OdooEnum("EST5EDT")]
        EST5EDT = 387,

        [OdooEnum("Egypt")]
        Egypt = 388,

        [OdooEnum("Eire")]
        Eire = 389,

        [OdooEnum("Europe/Amsterdam")]
        EuropeAmsterdam = 390,

        [OdooEnum("Europe/Andorra")]
        EuropeAndorra = 391,

        [OdooEnum("Europe/Astrakhan")]
        EuropeAstrakhan = 392,

        [OdooEnum("Europe/Athens")]
        EuropeAthens = 393,

        [OdooEnum("Europe/Belfast")]
        EuropeBelfast = 394,

        [OdooEnum("Europe/Belgrade")]
        EuropeBelgrade = 395,

        [OdooEnum("Europe/Berlin")]
        EuropeBerlin = 396,

        [OdooEnum("Europe/Bratislava")]
        EuropeBratislava = 397,

        [OdooEnum("Europe/Brussels")]
        EuropeBrussels = 398,

        [OdooEnum("Europe/Bucharest")]
        EuropeBucharest = 399,

        [OdooEnum("Europe/Budapest")]
        EuropeBudapest = 400,

        [OdooEnum("Europe/Busingen")]
        EuropeBusingen = 401,

        [OdooEnum("Europe/Chisinau")]
        EuropeChisinau = 402,

        [OdooEnum("Europe/Copenhagen")]
        EuropeCopenhagen = 403,

        [OdooEnum("Europe/Dublin")]
        EuropeDublin = 404,

        [OdooEnum("Europe/Gibraltar")]
        EuropeGibraltar = 405,

        [OdooEnum("Europe/Guernsey")]
        EuropeGuernsey = 406,

        [OdooEnum("Europe/Helsinki")]
        EuropeHelsinki = 407,

        [OdooEnum("Europe/Isle_of_Man")]
        EuropeIsleOfMan = 408,

        [OdooEnum("Europe/Istanbul")]
        EuropeIstanbul = 409,

        [OdooEnum("Europe/Jersey")]
        EuropeJersey = 410,

        [OdooEnum("Europe/Kaliningrad")]
        EuropeKaliningrad = 411,

        [OdooEnum("Europe/Kiev")]
        EuropeKiev = 412,

        [OdooEnum("Europe/Kirov")]
        EuropeKirov = 413,

        [OdooEnum("Europe/Lisbon")]
        EuropeLisbon = 414,

        [OdooEnum("Europe/Ljubljana")]
        EuropeLjubljana = 415,

        [OdooEnum("Europe/London")]
        EuropeLondon = 416,

        [OdooEnum("Europe/Luxembourg")]
        EuropeLuxembourg = 417,

        [OdooEnum("Europe/Madrid")]
        EuropeMadrid = 418,

        [OdooEnum("Europe/Malta")]
        EuropeMalta = 419,

        [OdooEnum("Europe/Mariehamn")]
        EuropeMariehamn = 420,

        [OdooEnum("Europe/Minsk")]
        EuropeMinsk = 421,

        [OdooEnum("Europe/Monaco")]
        EuropeMonaco = 422,

        [OdooEnum("Europe/Moscow")]
        EuropeMoscow = 423,

        [OdooEnum("Europe/Nicosia")]
        EuropeNicosia = 424,

        [OdooEnum("Europe/Oslo")]
        EuropeOslo = 425,

        [OdooEnum("Europe/Paris")]
        EuropeParis = 426,

        [OdooEnum("Europe/Podgorica")]
        EuropePodgorica = 427,

        [OdooEnum("Europe/Prague")]
        EuropePrague = 428,

        [OdooEnum("Europe/Riga")]
        EuropeRiga = 429,

        [OdooEnum("Europe/Rome")]
        EuropeRome = 430,

        [OdooEnum("Europe/Samara")]
        EuropeSamara = 431,

        [OdooEnum("Europe/San_Marino")]
        EuropeSanMarino = 432,

        [OdooEnum("Europe/Sarajevo")]
        EuropeSarajevo = 433,

        [OdooEnum("Europe/Saratov")]
        EuropeSaratov = 434,

        [OdooEnum("Europe/Simferopol")]
        EuropeSimferopol = 435,

        [OdooEnum("Europe/Skopje")]
        EuropeSkopje = 436,

        [OdooEnum("Europe/Sofia")]
        EuropeSofia = 437,

        [OdooEnum("Europe/Stockholm")]
        EuropeStockholm = 438,

        [OdooEnum("Europe/Tallinn")]
        EuropeTallinn = 439,

        [OdooEnum("Europe/Tirane")]
        EuropeTirane = 440,

        [OdooEnum("Europe/Tiraspol")]
        EuropeTiraspol = 441,

        [OdooEnum("Europe/Ulyanovsk")]
        EuropeUlyanovsk = 442,

        [OdooEnum("Europe/Uzhgorod")]
        EuropeUzhgorod = 443,

        [OdooEnum("Europe/Vaduz")]
        EuropeVaduz = 444,

        [OdooEnum("Europe/Vatican")]
        EuropeVatican = 445,

        [OdooEnum("Europe/Vienna")]
        EuropeVienna = 446,

        [OdooEnum("Europe/Vilnius")]
        EuropeVilnius = 447,

        [OdooEnum("Europe/Volgograd")]
        EuropeVolgograd = 448,

        [OdooEnum("Europe/Warsaw")]
        EuropeWarsaw = 449,

        [OdooEnum("Europe/Zagreb")]
        EuropeZagreb = 450,

        [OdooEnum("Europe/Zaporozhye")]
        EuropeZaporozhye = 451,

        [OdooEnum("Europe/Zurich")]
        EuropeZurich = 452,

        [OdooEnum("GB")]
        GB = 453,

        [OdooEnum("GB-Eire")]
        GBEire = 454,

        [OdooEnum("GMT")]
        GMT = 455,

        [OdooEnum("GMT+0")]
        Gmtplus0 = 456,

        [OdooEnum("GMT-0")]
        GMT0 = 457,


        [OdooEnum("Greenwich")]
        Greenwich = 459,

        [OdooEnum("HST")]
        HST = 460,

        [OdooEnum("Hongkong")]
        Hongkong = 461,

        [OdooEnum("Iceland")]
        Iceland = 462,

        [OdooEnum("Indian/Antananarivo")]
        IndianAntananarivo = 463,

        [OdooEnum("Indian/Chagos")]
        IndianChagos = 464,

        [OdooEnum("Indian/Christmas")]
        IndianChristmas = 465,

        [OdooEnum("Indian/Cocos")]
        IndianCocos = 466,

        [OdooEnum("Indian/Comoro")]
        IndianComoro = 467,

        [OdooEnum("Indian/Kerguelen")]
        IndianKerguelen = 468,

        [OdooEnum("Indian/Mahe")]
        IndianMahe = 469,

        [OdooEnum("Indian/Maldives")]
        IndianMaldives = 470,

        [OdooEnum("Indian/Mauritius")]
        IndianMauritius = 471,

        [OdooEnum("Indian/Mayotte")]
        IndianMayotte = 472,

        [OdooEnum("Indian/Reunion")]
        IndianReunion = 473,

        [OdooEnum("Iran")]
        Iran = 474,

        [OdooEnum("Israel")]
        Israel = 475,

        [OdooEnum("Jamaica")]
        Jamaica = 476,

        [OdooEnum("Japan")]
        Japan = 477,

        [OdooEnum("Kwajalein")]
        Kwajalein = 478,

        [OdooEnum("Libya")]
        Libya = 479,

        [OdooEnum("MET")]
        MET = 480,

        [OdooEnum("MST")]
        MST = 481,

        [OdooEnum("MST7MDT")]
        MST7MDT = 482,

        [OdooEnum("Mexico/BajaNorte")]
        MexicoBajanorte = 483,

        [OdooEnum("Mexico/BajaSur")]
        MexicoBajasur = 484,

        [OdooEnum("Mexico/General")]
        MexicoGeneral = 485,

        [OdooEnum("NZ")]
        NZ = 486,

        [OdooEnum("NZ-CHAT")]
        NZCHAT = 487,

        [OdooEnum("Navajo")]
        Navajo = 488,

        [OdooEnum("PRC")]
        PRC = 489,

        [OdooEnum("PST8PDT")]
        PST8PDT = 490,

        [OdooEnum("Pacific/Apia")]
        PacificApia = 491,

        [OdooEnum("Pacific/Auckland")]
        PacificAuckland = 492,

        [OdooEnum("Pacific/Bougainville")]
        PacificBougainville = 493,

        [OdooEnum("Pacific/Chatham")]
        PacificChatham = 494,

        [OdooEnum("Pacific/Chuuk")]
        PacificChuuk = 495,

        [OdooEnum("Pacific/Easter")]
        PacificEaster = 496,

        [OdooEnum("Pacific/Efate")]
        PacificEfate = 497,

        [OdooEnum("Pacific/Enderbury")]
        PacificEnderbury = 498,

        [OdooEnum("Pacific/Fakaofo")]
        PacificFakaofo = 499,

        [OdooEnum("Pacific/Fiji")]
        PacificFiji = 500,

        [OdooEnum("Pacific/Funafuti")]
        PacificFunafuti = 501,

        [OdooEnum("Pacific/Galapagos")]
        PacificGalapagos = 502,

        [OdooEnum("Pacific/Gambier")]
        PacificGambier = 503,

        [OdooEnum("Pacific/Guadalcanal")]
        PacificGuadalcanal = 504,

        [OdooEnum("Pacific/Guam")]
        PacificGuam = 505,

        [OdooEnum("Pacific/Honolulu")]
        PacificHonolulu = 506,

        [OdooEnum("Pacific/Johnston")]
        PacificJohnston = 507,

        [OdooEnum("Pacific/Kiritimati")]
        PacificKiritimati = 508,

        [OdooEnum("Pacific/Kosrae")]
        PacificKosrae = 509,

        [OdooEnum("Pacific/Kwajalein")]
        PacificKwajalein = 510,

        [OdooEnum("Pacific/Majuro")]
        PacificMajuro = 511,

        [OdooEnum("Pacific/Marquesas")]
        PacificMarquesas = 512,

        [OdooEnum("Pacific/Midway")]
        PacificMidway = 513,

        [OdooEnum("Pacific/Nauru")]
        PacificNauru = 514,

        [OdooEnum("Pacific/Niue")]
        PacificNiue = 515,

        [OdooEnum("Pacific/Norfolk")]
        PacificNorfolk = 516,

        [OdooEnum("Pacific/Noumea")]
        PacificNoumea = 517,

        [OdooEnum("Pacific/Pago_Pago")]
        PacificPagoPago = 518,

        [OdooEnum("Pacific/Palau")]
        PacificPalau = 519,

        [OdooEnum("Pacific/Pitcairn")]
        PacificPitcairn = 520,

        [OdooEnum("Pacific/Pohnpei")]
        PacificPohnpei = 521,

        [OdooEnum("Pacific/Ponape")]
        PacificPonape = 522,

        [OdooEnum("Pacific/Port_Moresby")]
        PacificPortMoresby = 523,

        [OdooEnum("Pacific/Rarotonga")]
        PacificRarotonga = 524,

        [OdooEnum("Pacific/Saipan")]
        PacificSaipan = 525,

        [OdooEnum("Pacific/Samoa")]
        PacificSamoa = 526,

        [OdooEnum("Pacific/Tahiti")]
        PacificTahiti = 527,

        [OdooEnum("Pacific/Tarawa")]
        PacificTarawa = 528,

        [OdooEnum("Pacific/Tongatapu")]
        PacificTongatapu = 529,

        [OdooEnum("Pacific/Truk")]
        PacificTruk = 530,

        [OdooEnum("Pacific/Wake")]
        PacificWake = 531,

        [OdooEnum("Pacific/Wallis")]
        PacificWallis = 532,

        [OdooEnum("Pacific/Yap")]
        PacificYap = 533,

        [OdooEnum("Poland")]
        Poland = 534,

        [OdooEnum("Portugal")]
        Portugal = 535,

        [OdooEnum("ROC")]
        ROC = 536,

        [OdooEnum("ROK")]
        ROK = 537,

        [OdooEnum("Singapore")]
        Singapore = 538,

        [OdooEnum("Turkey")]
        Turkey = 539,

        [OdooEnum("UCT")]
        UCT = 540,

        [OdooEnum("US/Alaska")]
        USAlaska = 541,

        [OdooEnum("US/Aleutian")]
        USAleutian = 542,

        [OdooEnum("US/Arizona")]
        USArizona = 543,

        [OdooEnum("US/Central")]
        USCentral = 544,

        [OdooEnum("US/East-Indiana")]
        USEastIndiana = 545,

        [OdooEnum("US/Eastern")]
        USEastern = 546,

        [OdooEnum("US/Hawaii")]
        USHawaii = 547,

        [OdooEnum("US/Indiana-Starke")]
        USIndianaStarke = 548,

        [OdooEnum("US/Michigan")]
        USMichigan = 549,

        [OdooEnum("US/Mountain")]
        USMountain = 550,

        [OdooEnum("US/Pacific")]
        USPacific = 551,

        [OdooEnum("US/Samoa")]
        USSamoa = 552,

        [OdooEnum("UTC")]
        UTC = 553,

        [OdooEnum("Universal")]
        Universal = 554,

        [OdooEnum("W-SU")]
        WSU = 555,

        [OdooEnum("WET")]
        WET = 556,

        [OdooEnum("Zulu")]
        Zulu = 557,

        [OdooEnum("Etc/GMT")]
        EtcGMT = 558,

        [OdooEnum("Etc/GMT+0")]
        EtcGmtplus0 = 559,

        [OdooEnum("Etc/GMT+1")]
        EtcGmtplus1 = 560,

        [OdooEnum("Etc/GMT+10")]
        EtcGmtplus10 = 561,

        [OdooEnum("Etc/GMT+11")]
        EtcGmtplus11 = 562,

        [OdooEnum("Etc/GMT+12")]
        EtcGmtplus12 = 563,

        [OdooEnum("Etc/GMT+2")]
        EtcGmtplus2 = 564,

        [OdooEnum("Etc/GMT+3")]
        EtcGmtplus3 = 565,

        [OdooEnum("Etc/GMT+4")]
        EtcGmtplus4 = 566,

        [OdooEnum("Etc/GMT+5")]
        EtcGmtplus5 = 567,

        [OdooEnum("Etc/GMT+6")]
        EtcGmtplus6 = 568,

        [OdooEnum("Etc/GMT+7")]
        EtcGmtplus7 = 569,

        [OdooEnum("Etc/GMT+8")]
        EtcGmtplus8 = 570,

        [OdooEnum("Etc/GMT+9")]
        EtcGmtplus9 = 571,

        [OdooEnum("Etc/GMT-0")]
        EtcGMT0 = 572,

        [OdooEnum("Etc/GMT-1")]
        EtcGMT1 = 573,

        [OdooEnum("Etc/GMT-10")]
        EtcGMT10 = 574,

        [OdooEnum("Etc/GMT-11")]
        EtcGMT11 = 575,

        [OdooEnum("Etc/GMT-12")]
        EtcGMT12 = 576,

        [OdooEnum("Etc/GMT-13")]
        EtcGMT13 = 577,

        [OdooEnum("Etc/GMT-14")]
        EtcGMT14 = 578,

        [OdooEnum("Etc/GMT-2")]
        EtcGMT2 = 579,

        [OdooEnum("Etc/GMT-3")]
        EtcGMT3 = 580,

        [OdooEnum("Etc/GMT-4")]
        EtcGMT4 = 581,

        [OdooEnum("Etc/GMT-5")]
        EtcGMT5 = 582,

        [OdooEnum("Etc/GMT-6")]
        EtcGMT6 = 583,

        [OdooEnum("Etc/GMT-7")]
        EtcGMT7 = 584,

        [OdooEnum("Etc/GMT-8")]
        EtcGMT8 = 585,

        [OdooEnum("Etc/GMT-9")]
        EtcGMT9 = 586,

      
        [OdooEnum("Etc/Greenwich")]
        EtcGreenwich = 588,

        [OdooEnum("Etc/UCT")]
        EtcUCT = 589,

        [OdooEnum("Etc/UTC")]
        EtcUTC = 590,

        [OdooEnum("Etc/Universal")]
        EtcUniversal = 591,

        [OdooEnum("Etc/Zulu")]
        EtcZulu = 592,
    }


    // Invoice & Delivery addresses are used in sales orders. Private addresses are only visible by authorized users.
    public enum AddressTypeResPartnerOdooEnum
    {
        [OdooEnum("contact")]
        Contact = 1,

        [OdooEnum("invoice")]
        InvoiceAddress = 2,

        [OdooEnum("delivery")]
        DeliveryAddress = 3,

        [OdooEnum("other")]
        OtherAddress = 4,

        [OdooEnum("private")]
        PrivateAddress = 5,
    }


    public enum CompanyTypeResPartnerOdooEnum
    {
        [OdooEnum("person")]
        Individual = 1,

        [OdooEnum("company")]
        Company = 2,
    }


    // Status based on activities
    // Overdue: Due date is already passed
    // Today: Activity date is today
    // Planned: Future activities.
    public enum ActivityStateResPartnerOdooEnum
    {
        [OdooEnum("overdue")]
        Overdue = 1,

        [OdooEnum("today")]
        Today = 2,

        [OdooEnum("planned")]
        Planned = 3,
    }


    // Type of the exception activity on record.
    public enum ActivityExceptionDecorationResPartnerOdooEnum
    {
        [OdooEnum("warning")]
        Alert = 1,

        [OdooEnum("danger")]
        Error = 2,
    }


    public enum DegreeOfTrustYouHaveInThisDebtorResPartnerOdooEnum
    {
        [OdooEnum("good")]
        GoodDebtor = 1,

        [OdooEnum("normal")]
        NormalDebtor = 2,

        [OdooEnum("bad")]
        BadDebtor = 3,
    }


    // Selecting the "Warning" option will notify user with the message, Selecting "Blocking Message" will throw an exception with the message and block the flow. The Message has to be written in the next field.
    public enum InvoiceResPartnerOdooEnum
    {
        [OdooEnum("no-message")]
        NoMessage = 1,

        [OdooEnum("warning")]
        Warning = 2,

        [OdooEnum("block")]
        BlockingMessage = 3,
    }


    // Selecting the "Warning" option will notify user with the message, Selecting "Blocking Message" will throw an exception with the message and block the flow. The Message has to be written in the next field.
    public enum StockPickingResPartnerOdooEnum
    {
        [OdooEnum("no-message")]
        NoMessage = 1,

        [OdooEnum("warning")]
        Warning = 2,

        [OdooEnum("block")]
        BlockingMessage = 3,
    }


    // Selecting the "Warning" option will notify user with the message, Selecting "Blocking Message" will throw an exception with the message and block the flow. The Message has to be written in the next field.
    public enum PurchaseOrderResPartnerOdooEnum
    {
        [OdooEnum("no-message")]
        NoMessage = 1,

        [OdooEnum("warning")]
        Warning = 2,

        [OdooEnum("block")]
        BlockingMessage = 3,
    }


    // Selecting the "Warning" option will notify user with the message, Selecting "Blocking Message" will throw an exception with the message and block the flow. The Message has to be written in the next field.
    public enum SalesWarningsResPartnerOdooEnum
    {
        [OdooEnum("no-message")]
        NoMessage = 1,

        [OdooEnum("warning")]
        Warning = 2,

        [OdooEnum("block")]
        BlockingMessage = 3,
    }

}