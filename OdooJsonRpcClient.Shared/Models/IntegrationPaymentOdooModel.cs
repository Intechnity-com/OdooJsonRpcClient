using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small account.payment model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("account.payment")]
    public class IntegrationPaymentOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("state")]
        public string State { get; set; }

        [OdooProperty("amount")]
        public decimal Amount { get; set; }

        [OdooProperty("partner_id")]
        public long? PartnerId { get; set; }
    }
}
