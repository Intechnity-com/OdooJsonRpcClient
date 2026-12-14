using System;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTable("account.account.type")]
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
        [OdooEnum("other")]
        Regular = 1,

        [OdooEnum("receivable")]
        Receivable = 2,

        [OdooEnum("payable")]
        Payable = 3,

        [OdooEnum("liquidity")]
        Liquidity = 4,
    }


    // The 'Internal Group' is used to filter accounts based on the internal group set on the account type.
    public enum InternalGroupAccountAccountTypeOdooEnum
    {
        [OdooEnum("equity")]
        Equity = 1,

        [OdooEnum("asset")]
        Asset = 2,

        [OdooEnum("liability")]
        Liability = 3,

        [OdooEnum("income")]
        Income = 4,

        [OdooEnum("expense")]
        Expense = 5,

        [OdooEnum("off_balance")]
        OffBalance = 6,
    }

}