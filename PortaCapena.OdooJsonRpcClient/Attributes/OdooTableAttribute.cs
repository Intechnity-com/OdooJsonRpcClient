using System;

namespace PortaCapena.OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Odoo model name of a model class, e.g. <c>[OdooTable("res.partner")]</c>.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class OdooTableAttribute : Attribute
    {
        /// <summary>Odoo model name.</summary>
        public string Name { get; }

        /// <summary>Model version. Not used by the library.</summary>
        public double Version { get; set; } = 1.0;

        /// <param name="name">Odoo model name, e.g. <c>res.partner</c>.</param>
        public OdooTableAttribute(string name)
        {
            Name = name;
        }
    }
}
