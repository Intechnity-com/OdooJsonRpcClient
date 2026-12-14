using System;

namespace OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Odoo key of a selection value on an enum member, e.g. <c>[OdooEnum("draft")]</c>.
    /// <c>[EnumMember(Value = "draft")]</c> from <c>System.Runtime.Serialization</c> is also supported.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class OdooEnumAttribute : Attribute
    {
        /// <summary>Odoo key of the selection value.</summary>
        public string Value { get; }

        /// <param name="value">Odoo key of the selection value, e.g. <c>draft</c>.</param>
        public OdooEnumAttribute(string value)
        {
            Value = value;
        }
    }
}
