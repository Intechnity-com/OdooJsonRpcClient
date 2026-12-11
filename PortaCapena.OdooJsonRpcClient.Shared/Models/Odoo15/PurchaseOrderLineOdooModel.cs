using System;
using System.Runtime.Serialization;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("purchase.order.line")]
    public class PurchaseOrderLineOdooModel : IOdooModel
    {

        // required
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        // required
        [OdooProperty("product_qty")]
        public double ProductQty { get; set; }

        [OdooProperty("product_uom_qty")]
        public double? ProductUomQty { get; set; }

        [OdooProperty("date_planned")]
        public DateTime? DatePlanned { get; set; }

        // account.tax
        [OdooProperty("taxes_id")]
        public long[] TaxesId { get; set; }

        // uom.uom
        [OdooProperty("product_uom")]
        public long? ProductUom { get; set; }

        // uom.category
        [OdooProperty("product_uom_category_id")]
        public long? ProductUomCategoryId { get; set; }

        // product.product
        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        [OdooProperty("product_type")]
        public ProductTypePurchaseOrderLineOdooEnum? ProductType { get; set; }

        // required
        [OdooProperty("price_unit")]
        public double PriceUnit { get; set; }

        [OdooProperty("price_subtotal")]
        public decimal? PriceSubtotal { get; set; }

        [OdooProperty("price_total")]
        public decimal? PriceTotal { get; set; }

        [OdooProperty("price_tax")]
        public double? PriceTax { get; set; }

        // purchase.order
        // required
        [OdooProperty("order_id")]
        public long OrderId { get; set; }

        // account.analytic.account
        [OdooProperty("account_analytic_id")]
        public long? AccountAnalyticId { get; set; }

        // account.analytic.tag
        [OdooProperty("analytic_tag_ids")]
        public long[] AnalyticTagIds { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        [OdooProperty("state")]
        public StatusPurchaseOrderLineOdooEnum? State { get; set; }

        // account.move.line
        [OdooProperty("invoice_lines")]
        public long[] InvoiceLines { get; set; }

        [OdooProperty("qty_invoiced")]
        public double? QtyInvoiced { get; set; }

        [OdooProperty("qty_received_method")]
        public ReceivedQtyMethodPurchaseOrderLineOdooEnum? QtyReceivedMethod { get; set; }

        [OdooProperty("qty_received")]
        public double? QtyReceived { get; set; }

        [OdooProperty("qty_received_manual")]
        public double? QtyReceivedManual { get; set; }

        [OdooProperty("qty_to_invoice")]
        public double? QtyToInvoice { get; set; }

        // res.partner
        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        [OdooProperty("date_order")]
        public DateTime? DateOrder { get; set; }

        [OdooProperty("display_type")]
        public DisplayTypePurchaseOrderLineOdooEnum? DisplayType { get; set; }

        // sale.order
        [OdooProperty("sale_order_id")]
        public long? SaleOrderId { get; set; }

        // sale.order.line
        [OdooProperty("sale_line_id")]
        public long? SaleLineId { get; set; }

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


    // A storable product is a product for which you manage stock. The Inventory app has to be installed.
    // A consumable product is a product for which stock is not managed.
    // A service is a non-material product you provide.
    public enum ProductTypePurchaseOrderLineOdooEnum
    {
        [EnumMember(Value = "consu")]
        Consumable = 1,

        [EnumMember(Value = "service")]
        Service = 2,

        [EnumMember(Value = "product")]
        StorableProduct = 3,
    }


    public enum StatusPurchaseOrderLineOdooEnum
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


    // According to product configuration, the received quantity can be automatically computed by mechanism :
    //   - Manual: the quantity is set manually on the line
    //   - Stock Moves: the quantity comes from confirmed pickings
    // 
    public enum ReceivedQtyMethodPurchaseOrderLineOdooEnum
    {
        [EnumMember(Value = "manual")]
        Manual = 1,

        [EnumMember(Value = "stock_moves")]
        StockMoves = 2,
    }


    // Technical field for UX purpose.
    public enum DisplayTypePurchaseOrderLineOdooEnum
    {
        [EnumMember(Value = "line_section")]
        Section = 1,

        [EnumMember(Value = "line_note")]
        Note = 2,
    }

}