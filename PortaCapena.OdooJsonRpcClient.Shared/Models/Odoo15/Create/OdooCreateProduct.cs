using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Odoo15.Create
{
    [OdooTableName("product.product")]
    public class OdooCreateProduct : IOdooCreateModel
    {
        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("uom_id")]
        public int UomId { get; set; }

        [OdooProperty("uom_po_id")]
        public int UomPoId { get; set; }

    }
}