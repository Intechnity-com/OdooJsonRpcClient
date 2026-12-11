using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo19
{
    /// <summary>
    /// Invoice "Send &amp; Print" wizard (Odoo 17+) - integration tests.
    /// </summary>
    [OdooTableName("account.move.send.wizard")]
    public class IntegrationInvoiceSendWizardOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("move_id")]
        public long? MoveId { get; set; }

        [OdooProperty("sending_methods")]
        public string[] SendingMethods { get; set; }
    }
}
