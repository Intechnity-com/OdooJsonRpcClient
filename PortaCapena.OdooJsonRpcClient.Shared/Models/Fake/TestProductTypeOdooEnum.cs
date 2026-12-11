using System.Runtime.Serialization;

namespace PortaCapena.OdooJsonRpcClient.Shared.Models.Fake
{
    /// <summary>
    /// Selection enum without Newtonsoft <c>[JsonConverter(typeof(StringEnumConverter))]</c>.
    /// </summary>
    public enum TestProductTypeOdooEnum
    {
        [EnumMember(Value = "consu")]
        Goods = 1,

        [EnumMember(Value = "service")]
        Service = 2,
    }
}
