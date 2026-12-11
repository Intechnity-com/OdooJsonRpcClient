using System;

namespace PortaCapena.OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Old name of <see cref="OdooTableAttribute"/>; still works.
    /// </summary>
    [Obsolete("Use [OdooTable] instead.")]
    [AttributeUsage(AttributeTargets.Class)]
    public class OdooTableNameAttribute : OdooTableAttribute
    {
        // Old public fields kept - binary compatibility with code compiled against previous versions.

        /// <summary>Odoo model name.</summary>
        public new string Name;

        /// <summary>Model version. Not used by the library.</summary>
        public new double Version;

        /// <param name="name">Odoo model name, e.g. <c>res.partner</c>.</param>
        public OdooTableNameAttribute(string name) : base(name)
        {
            Name = name;
            Version = 1.0;
        }
    }
}
