using System;

namespace PortaCapena.OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Odoo field name of a model property, e.g. <c>[OdooProperty("partner_id")]</c>.
    /// Alternative to Newtonsoft <c>[JsonProperty]</c>: models with <see cref="OdooPropertyAttribute"/> need no <c>[JsonConverter]</c> nor Newtonsoft attributes.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class OdooPropertyAttribute : Attribute
    {
        /// <summary>Odoo field name.</summary>
        public string Name { get; }

        /// <param name="name">Odoo field name, e.g. <c>partner_id</c>.</param>
        public OdooPropertyAttribute(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}
