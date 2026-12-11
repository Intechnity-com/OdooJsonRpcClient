using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("account.account")]
    public class AccountAccountOdooModel : IOdooModel
    {

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        // required
        [OdooProperty("code")]
        public string Code { get; set; }

        [OdooProperty("deprecated")]
        public bool? Deprecated { get; set; }

        [OdooProperty("used")]
        public bool? Used { get; set; }

        // account.account.type
        // required
        [OdooProperty("user_type_id")]
        public long UserTypeId { get; set; }

        [OdooProperty("internal_type")]
        public InternalTypeAccountAccountOdooEnum? InternalType { get; set; }

        [OdooProperty("internal_group")]
        public InternalGroupAccountAccountOdooEnum? InternalGroup { get; set; }

        [OdooProperty("reconcile")]
        public bool? Reconcile { get; set; }

        // account.tax
        [OdooProperty("tax_ids")]
        public long[] TaxIds { get; set; }

        [OdooProperty("note")]
        public string Note { get; set; }

        // res.company
        // required
        [OdooProperty("company_id")]
        public long CompanyId { get; set; }

        // account.account.tag
        [OdooProperty("tag_ids")]
        public long[] TagIds { get; set; }

        // account.group
        [OdooProperty("group_id")]
        public long? GroupId { get; set; }

        // account.root
        [OdooProperty("root_id")]
        public long? RootId { get; set; }

        // account.journal
        [OdooProperty("allowed_journal_ids")]
        public long[] AllowedJournalIds { get; set; }

        [OdooProperty("opening_debit")]
        public decimal? OpeningDebit { get; set; }

        [OdooProperty("opening_credit")]
        public decimal? OpeningCredit { get; set; }

        [OdooProperty("opening_balance")]
        public decimal? OpeningBalance { get; set; }

        [OdooProperty("is_off_balance")]
        public bool? IsOffBalance { get; set; }

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        // res.currency
        [OdooProperty("exclude_provision_currency_ids")]
        public long[] ExcludeProvisionCurrencyIds { get; set; }

        // account.asset
        [OdooProperty("asset_model")]
        public long? AssetModel { get; set; }

        // required
        [OdooProperty("create_asset")]
        public CreateAssetAccountAccountOdooEnum CreateAsset { get; set; }

        [OdooProperty("can_create_asset")]
        public bool? CanCreateAsset { get; set; }

        [OdooProperty("form_view_ref")]
        public string FormViewRef { get; set; }

        [OdooProperty("asset_type")]
        public AssetTypeAccountAccountOdooEnum? AssetType { get; set; }

        [OdooProperty("multiple_assets_per_line")]
        public bool? MultipleAssetsPerLine { get; set; }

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
    public enum InternalTypeAccountAccountOdooEnum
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
    public enum InternalGroupAccountAccountOdooEnum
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


    public enum CreateAssetAccountAccountOdooEnum
    {
        [EnumMember(Value = "no")]
        No = 1,

        [EnumMember(Value = "draft")]
        CreateInDraft = 2,

        [EnumMember(Value = "validate")]
        CreateAndValidate = 3,
    }


    public enum AssetTypeAccountAccountOdooEnum
    {
        [EnumMember(Value = "sale")]
        DeferredRevenue = 1,

        [EnumMember(Value = "expense")]
        DeferredExpense = 2,

        [EnumMember(Value = "purchase")]
        Asset = 3,
    }

}