using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// External ids (xml ids) of records - integration tests.
    /// </summary>
    [OdooTableName("ir.model.data")]
    public class IntegrationModelDataOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("module")]
        public string Module { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("res_id")]
        public long ResId { get; set; }
    }
}
