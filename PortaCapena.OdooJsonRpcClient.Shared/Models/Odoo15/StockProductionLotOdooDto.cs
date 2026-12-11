using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("stock.production.lot")]
    public class StockProductionLotOdooDto : IOdooModel
    {

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("ref")]
        public string Ref { get; set; }

        // product.product
        [OdooProperty("product_id")]
        public long ProductId { get; set; }

        // uom.uom
        [OdooProperty("product_uom_id")]
        public long? ProductUomId { get; set; }

        // stock.quant
        [OdooProperty("quant_ids")]
        public long[] QuantIds { get; set; }

        [OdooProperty("product_qty")]
        public double? ProductQty { get; set; }

        [OdooProperty("note")]
        public string Note { get; set; }

        [OdooProperty("display_complete")]
        public bool? DisplayComplete { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long CompanyId { get; set; }

        // purchase.order
        [OdooProperty("purchase_order_ids")]
        public long[] PurchaseOrderIds { get; set; }

        [OdooProperty("purchase_order_count")]
        public int? PurchaseOrderCount { get; set; }

        // sale.order
        [OdooProperty("sale_order_ids")]
        public long[] SaleOrderIds { get; set; }

        [OdooProperty("sale_order_count")]
        public int? SaleOrderCount { get; set; }

        // mail.activity
        [OdooProperty("activity_ids")]
        public long[] ActivityIds { get; set; }

        [OdooProperty("activity_state")]
        public string ActivityState { get; set; }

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
        public string ActivityExceptionDecoration { get; set; }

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