using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small account.move.line model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("account.move.line")]
    public class IntegrationMoveLineOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("move_id")]
        public long? MoveId { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("account_id")]
        public long? AccountId { get; set; }

        [OdooProperty("debit")]
        public decimal? Debit { get; set; }

        [OdooProperty("credit")]
        public decimal? Credit { get; set; }

        [OdooProperty("quantity")]
        public double? Quantity { get; set; }

        [OdooProperty("price_unit")]
        public decimal? PriceUnit { get; set; }

        [OdooProperty("tax_ids")]
        public long[] TaxIds { get; set; }

        [OdooInclude(nameof(TaxIds))]
        public IntegrationTaxOdooModel[] Taxes { get; set; }
    }
}
