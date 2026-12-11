using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models
{
    /// <summary>
    /// Small ir.attachment model - works with Odoo 15 and 19 in integration tests.
    /// </summary>
    [OdooTableName("ir.attachment")]
    public class IntegrationAttachmentOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// File content as base64.
        /// </summary>
        [OdooProperty("datas")]
        public string Datas { get; set; }

        [OdooProperty("mimetype")]
        public string Mimetype { get; set; }

        [OdooProperty("res_model")]
        public string ResModel { get; set; }

        [OdooProperty("res_id")]
        public long? ResId { get; set; }

        [OdooProperty("file_size")]
        public long? FileSize { get; set; }

        [OdooProperty("store_fname")]
        public string StoreFname { get; set; }
    }
}
