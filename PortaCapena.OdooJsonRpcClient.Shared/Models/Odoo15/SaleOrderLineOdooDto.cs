using System;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15
{
    [OdooTableName("sale.order.line")]
    public class SaleOrderLineOdooDto : IOdooModel
    {

        // sale.order
        [OdooProperty("order_id")]
        public long OrderId { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("sequence")]
        public int? Sequence { get; set; }

        // account.move.line
        [OdooProperty("invoice_lines")]
        public long[] InvoiceLines { get; set; }

        [OdooProperty("invoice_status")]
        public string InvoiceStatus { get; set; }

        [OdooProperty("price_unit")]
        public double PriceUnit { get; set; }

        [OdooProperty("price_subtotal")]
        public decimal? PriceSubtotal { get; set; }

        [OdooProperty("price_tax")]
        public double? PriceTax { get; set; }

        [OdooProperty("price_total")]
        public decimal? PriceTotal { get; set; }

        [OdooProperty("price_reduce")]
        public double? PriceReduce { get; set; }

        // account.tax
        [OdooProperty("tax_id")]
        public long[] TaxId { get; set; }

        [OdooProperty("price_reduce_taxinc")]
        public decimal? PriceReduceTaxinc { get; set; }

        [OdooProperty("price_reduce_taxexcl")]
        public decimal? PriceReduceTaxexcl { get; set; }

        [OdooProperty("discount")]
        public double? Discount { get; set; }

        // product.product
        [OdooProperty("product_id")]
        public long? ProductId { get; set; }

        // product.template
        [OdooProperty("product_template_id")]
        public long? ProductTemplateId { get; set; }

        [OdooProperty("product_updatable")]
        public bool? ProductUpdatable { get; set; }

        [OdooProperty("product_uom_qty")]
        public double ProductUomQty { get; set; }

        // uom.uom
        [OdooProperty("product_uom")]
        public long? ProductUom { get; set; }

        // uom.category
        [OdooProperty("product_uom_category_id")]
        public long? ProductUomCategoryId { get; set; }

        [OdooProperty("product_uom_readonly")]
        public bool? ProductUomReadonly { get; set; }

        // product.attribute.custom.value
        [OdooProperty("product_custom_attribute_value_ids")]
        public long[] ProductCustomAttributeValueIds { get; set; }

        // product.template.attribute.value
        [OdooProperty("product_no_variant_attribute_value_ids")]
        public long[] ProductNoVariantAttributeValueIds { get; set; }

        [OdooProperty("qty_delivered")]
        public double? QtyDelivered { get; set; }

        [OdooProperty("qty_delivered_manual")]
        public double? QtyDeliveredManual { get; set; }

        [OdooProperty("qty_to_invoice")]
        public double? QtyToInvoice { get; set; }

        [OdooProperty("qty_invoiced")]
        public double? QtyInvoiced { get; set; }

        [OdooProperty("untaxed_amount_invoiced")]
        public decimal? UntaxedAmountInvoiced { get; set; }

        [OdooProperty("untaxed_amount_to_invoice")]
        public decimal? UntaxedAmountToInvoice { get; set; }

        // res.users
        [OdooProperty("salesman_id")]
        public long? SalesmanId { get; set; }

        // res.currency
        [OdooProperty("currency_id")]
        public long? CurrencyId { get; set; }

        // res.company
        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        // res.partner
        [OdooProperty("order_partner_id")]
        public long? OrderPartnerId { get; set; }

        // account.analytic.tag
        [OdooProperty("analytic_tag_ids")]
        public long[] AnalyticTagIds { get; set; }

        // account.analytic.line
        [OdooProperty("analytic_line_ids")]
        public long[] AnalyticLineIds { get; set; }

        [OdooProperty("is_expense")]
        public bool? IsExpense { get; set; }

        [OdooProperty("is_downpayment")]
        public bool? IsDownpayment { get; set; }

        [OdooProperty("state")]
        public string State { get; set; }

        [OdooProperty("customer_lead")]
        public double CustomerLead { get; set; }

        [OdooProperty("display_type")]
        public string DisplayType { get; set; }

        // sale.order.option
        [OdooProperty("sale_order_option_ids")]
        public long[] SaleOrderOptionIds { get; set; }

        // purchase.order.line
        [OdooProperty("purchase_line_ids")]
        public long[] PurchaseLineIds { get; set; }

        [OdooProperty("purchase_line_count")]
        public int? PurchaseLineCount { get; set; }

        [OdooProperty("is_rental")]
        public bool? IsRental { get; set; }

        [OdooProperty("qty_returned")]
        public double? QtyReturned { get; set; }

        [OdooProperty("pickup_date")]
        public DateTime? PickupDate { get; set; }

        [OdooProperty("return_date")]
        public DateTime? ReturnDate { get; set; }

        [OdooProperty("reservation_begin")]
        public DateTime? ReservationBegin { get; set; }

        [OdooProperty("is_late")]
        public bool? IsLate { get; set; }

        [OdooProperty("is_product_rentable")]
        public bool? IsProductRentable { get; set; }

        [OdooProperty("rental_updatable")]
        public bool? RentalUpdatable { get; set; }

        [OdooProperty("qty_delivered_method")]
        public string QtyDeliveredMethod { get; set; }

        // product.packaging
        [OdooProperty("product_packaging")]
        public long? ProductPackaging { get; set; }

        // stock.location.route
        [OdooProperty("route_id")]
        public long? RouteId { get; set; }

        // stock.move
        [OdooProperty("move_ids")]
        public long[] MoveIds { get; set; }

        [OdooProperty("product_type")]
        public string ProductType { get; set; }

        [OdooProperty("virtual_available_at_date")]
        public double? VirtualAvailableAtDate { get; set; }

        [OdooProperty("scheduled_date")]
        public DateTime? ScheduledDate { get; set; }

        [OdooProperty("forecast_expected_date")]
        public DateTime? ForecastExpectedDate { get; set; }

        [OdooProperty("free_qty_today")]
        public double? FreeQtyToday { get; set; }

        [OdooProperty("qty_available_today")]
        public double? QtyAvailableToday { get; set; }

        // stock.warehouse
        [OdooProperty("warehouse_id")]
        public long? WarehouseId { get; set; }

        [OdooProperty("qty_to_deliver")]
        public double? QtyToDeliver { get; set; }

        [OdooProperty("is_mto")]
        public bool? IsMto { get; set; }

        [OdooProperty("display_qty_widget")]
        public bool? DisplayQtyWidget { get; set; }

        [OdooProperty("tracking")]
        public string Tracking { get; set; }

        // stock.production.lot
        [OdooProperty("reserved_lot_ids")]
        public long[] ReservedLotIds { get; set; }

        // stock.production.lot
        [OdooProperty("pickedup_lot_ids")]
        public long[] PickedupLotIds { get; set; }

        // stock.production.lot
        [OdooProperty("returned_lot_ids")]
        public long[] ReturnedLotIds { get; set; }

        // stock.production.lot
        [OdooProperty("unavailable_lot_ids")]
        public long[] UnavailableLotIds { get; set; }

        // sale.subscription
        [OdooProperty("subscription_id")]
        public long? SubscriptionId { get; set; }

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