using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small product.category model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTable("product.category")]
    public class IntegrationProductCategoryOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        [OdooProperty("parent_id")]
        public long? ParentId { get; set; }
    }
}
