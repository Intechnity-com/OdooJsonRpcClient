using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Shared.Models.Fake
{
    [OdooTable("test.country")]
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
