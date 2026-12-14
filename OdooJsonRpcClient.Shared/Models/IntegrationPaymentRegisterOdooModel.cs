using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// "Register payment" wizard of invoices (account.payment.register) - works with Odoo 15 and 19 in integration tests.
    /// Open it with <c>active_model</c> / <c>active_ids</c> of the invoices in context; amount and journal are filled by Odoo.
    /// </summary>
    [OdooTable("account.payment.register")]
    public class IntegrationPaymentRegisterOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("amount")]
        public decimal? Amount { get; set; }

        [OdooProperty("journal_id")]
        public long? JournalId { get; set; }
    }
}
