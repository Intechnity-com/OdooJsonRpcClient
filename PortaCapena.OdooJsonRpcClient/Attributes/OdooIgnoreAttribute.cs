using System;

namespace PortaCapena.OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Property that is not an Odoo field: not read, not selected and not sent to Odoo.
    /// Alternative to Newtonsoft <c>[JsonIgnore]</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class OdooIgnoreAttribute : Attribute
    {
    }
}
