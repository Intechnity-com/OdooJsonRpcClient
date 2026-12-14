using Newtonsoft.Json;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small account.move model - works with Odoo 15 and 19 in integration tests (invoice_pdf_report_file only in Odoo 17+).
    /// </summary>
    [OdooTable("account.move")]
    public class IntegrationInvoiceOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("move_type")]
        public string MoveType { get; set; }

        [JsonProperty("state")] // Newtonsoft attribute kept on purpose - backward compatibility
        public string State { get; set; }

        [OdooProperty("invoice_pdf_report_file")]
        public string InvoicePdfReportFile { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }

        [OdooInclude(nameof(PartnerId))]
        public IntegrationPartnerOdooModel Partner { get; set; }

        [OdooProperty("invoice_line_ids")]
        public long[] InvoiceLineIds { get; set; }

        [OdooInclude(nameof(InvoiceLineIds))]
        public IntegrationMoveLineOdooModel[] InvoiceLines { get; set; }

        [OdooProperty("company_id")]
        public long? CompanyId { get; set; }

        [OdooProperty("amount_total")]
        public decimal AmountTotal { get; set; }

        [OdooProperty("amount_residual")]
        public decimal AmountResidual { get; set; }

        [OdooProperty("payment_state")]
        public string PaymentState { get; set; }

        [OdooProperty("invoice_date")]
        public System.DateTime? InvoiceDate { get; set; }
    }
}
