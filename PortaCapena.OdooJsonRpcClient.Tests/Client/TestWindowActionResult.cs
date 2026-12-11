using PortaCapena.OdooJsonRpcClient.Attributes;

namespace PortaCapena.OdooJsonRpcClient.Tests.Client
{
    /// <summary>
    /// Plain result class (not an Odoo model) with library attributes only.
    /// </summary>
    public class TestWindowActionResult
    {
        [OdooProperty("res_model")]
        public string ResModel { get; set; }

        [OdooProperty("res_id")]
        public long ResId { get; set; }

        [OdooIgnore]
        public string Note { get; set; }
    }
}
