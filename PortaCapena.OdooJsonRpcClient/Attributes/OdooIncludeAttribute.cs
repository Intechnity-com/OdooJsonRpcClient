using System;

namespace PortaCapena.OdooJsonRpcClient.Attributes
{
    /// <summary>
    /// Marks a navigation property loaded with <c>Include</c> / <c>ThenInclude</c> of the query builder.
    /// Points to the foreign key property (many2one <c>long</c> / <c>long?</c>, or one2many / many2many <c>long[]</c>)
    /// whose ids are read from the related model, e.g.
    /// <c>[OdooInclude(nameof(PartnerId))] public ResPartnerOdooModel Partner { get; set; }</c>.
    /// The navigation property is not an Odoo field: it is skipped when reading and selecting fields.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class OdooIncludeAttribute : Attribute
    {
        /// <summary>Name of the .NET foreign key property, e.g. <c>nameof(PartnerId)</c>.</summary>
        public string ForeignKeyPropertyName { get; }

        /// <param name="foreignKeyPropertyName">Name of the .NET foreign key property, e.g. <c>nameof(PartnerId)</c>.</param>
        public OdooIncludeAttribute(string foreignKeyPropertyName)
        {
            ForeignKeyPropertyName = foreignKeyPropertyName ?? throw new ArgumentNullException(nameof(foreignKeyPropertyName));
        }
    }
}
