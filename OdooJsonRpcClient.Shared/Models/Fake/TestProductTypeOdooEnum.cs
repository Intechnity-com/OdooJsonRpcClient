using OdooJsonRpcClient.Attributes;

namespace OdooJsonRpcClient.Shared.Models.Fake
{
    /// <summary>
    /// Selection enum without Newtonsoft <c>[JsonConverter(typeof(StringEnumConverter))]</c>.
    /// </summary>
    public enum TestProductTypeOdooEnum
    {
        [OdooEnum("consu")]
        Goods = 1,

        [OdooEnum("service")]
        Service = 2,
    }
}
