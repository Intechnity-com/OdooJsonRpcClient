using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("res.partner.bank")]
    public class ResPartnerBankOdooModel : IOdooModel
    {

        [OdooProperty("active")]
        public bool? Active { get; set; }

        [OdooProperty("acc_type")]
        public TypeResPartnerBankOdooEnum? AccType { get; set; }

        // required
        [OdooProperty("acc_number")]
        public string AccNumber { get; set; }

        [OdooProperty("sanitized_acc_number")]
        public string SanitizedAccNumber { get; set; }

        [OdooProperty("acc_holder_name")]
        public string AccHolderName { get; set; }

        // res.partner
        // required
        [OdooProperty("partner_id")]
        public long PartnerId { get; set; }

        // res.bank
        [OdooProperty("bank_id")]
        public long? BankId { get; set; }

        [OdooProperty("bank_name")]
        public string BankName { get; set; }

        [OdooProperty("bank_bic")]
        public string BankBic { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        // account.journal
        [OdooProperty("journal_id")]
        public long[] JournalId { get; set; }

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


    // Bank account type: Normal or IBAN. Inferred from the bank account number.
    public enum TypeResPartnerBankOdooEnum
    {
        [EnumMember(Value = "bank")]
        Normal = 1,

        [EnumMember(Value = "iban")]
        IBAN = 2,
    }

}