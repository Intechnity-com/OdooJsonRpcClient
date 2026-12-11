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

        /// <summary>
        /// Skips the field when its value is null, so Odoo keeps its default / current value instead of clearing it,
        /// e.g. <c>[OdooProperty("type", IgnoreNull = true)]</c>. Used when sending models (create / update).
        /// </summary>
        public bool IgnoreNull { get; set; }

        /// <param name="name">Odoo field name, e.g. <c>partner_id</c>.</param>
        public OdooPropertyAttribute(string name)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}
