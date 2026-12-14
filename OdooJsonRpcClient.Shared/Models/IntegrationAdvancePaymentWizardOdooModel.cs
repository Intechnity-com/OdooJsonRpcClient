using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// "Create invoices" wizard of sale orders (sale.advance.payment.inv) - works with Odoo 15 and 19 in integration tests.
    /// Open it with <c>active_model</c> / <c>active_ids</c> of the orders in context.
    /// </summary>
    [OdooTable("sale.advance.payment.inv")]
    public class IntegrationAdvancePaymentWizardOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        /// <summary><c>delivered</c> - regular invoice, <c>percentage</c> / <c>fixed</c> - down payment.</summary>
        [OdooProperty("advance_payment_method")]
        public string AdvancePaymentMethod { get; set; }
    }
}
