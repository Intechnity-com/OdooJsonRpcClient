using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTableName("test.country")]
    public class TestCountryOdooModel : IOdooModel
    {
        [OdooProperty("id")]
        public long Id { get; set; }

        [OdooProperty("code")]
        public string Code { get; set; }

        [OdooProperty("currency_id")]
        public long CurrencyId { get; set; }
    }
}
