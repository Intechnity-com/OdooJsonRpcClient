using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("account.account.type")]
    public class AccountAccountTypeOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("include_initial_balance")]
        public bool? IncludeInitialBalance { get; set; }

        // required
        [OdooProperty("type")]
        public TypeAccountAccountTypeOdooEnum Type { get; set; }

        // required
        [OdooProperty("internal_group")]
        public InternalGroupAccountAccountTypeOdooEnum InternalGroup { get; set; }

        [OdooProperty("note")]
        public string Note { get; set; }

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


    // The 'Internal Type' is used for features available on different types of accounts: liquidity type is for cash or bank accounts, payable/receivable is for vendor/customer accounts.
    public enum TypeAccountAccountTypeOdooEnum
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
    public enum InternalGroupAccountAccountTypeOdooEnum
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

}