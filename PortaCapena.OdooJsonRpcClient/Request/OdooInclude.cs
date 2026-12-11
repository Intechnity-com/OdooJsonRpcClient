using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Result;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// One navigation property to load after the query (Include / ThenInclude) and its nested includes.
    /// </summary>
    internal abstract class OdooInclude
    {
        private static readonly long[] NoIds = new long[0];

        /// <summary>Navigation property set with the related records.</summary>
        public PropertyInfo Navigation { get; }
        /// <summary>Foreign key property (from <see cref="OdooIncludeAttribute"/>) with ids of the related records.</summary>
        public PropertyInfo ForeignKey { get; }
        /// <summary>Odoo field name of <see cref="ForeignKey"/>.</summary>
        public string ForeignKeyFieldName { get; }
        /// <summary>Includes loaded on the related records (ThenInclude).</summary>
        public OdooIncludeCollection Children { get; } = new OdooIncludeCollection();

        protected OdooInclude(PropertyInfo navigation, bool isCollection)
        {
            Navigation = navigation;

            var attribute = navigation.GetCustomAttribute<OdooIncludeAttribute>();
            if (attribute == null)
                throw new ArgumentException($"Property '{navigation.DeclaringType.Name}.{navigation.Name}' has no [{nameof(OdooIncludeAttribute)}] attribute with the foreign key property name, e.g. [OdooInclude(nameof(PartnerId))]");
            if (!navigation.CanWrite)
                throw new ArgumentException($"Property '{navigation.DeclaringType.Name}.{navigation.Name}' has no setter");

            ForeignKey = navigation.DeclaringType.GetProperty(attribute.ForeignKeyPropertyName, BindingFlags.Public | BindingFlags.Instance)
                ?? throw new ArgumentException($"Foreign key property '{attribute.ForeignKeyPropertyName}' of include '{navigation.DeclaringType.Name}.{navigation.Name}' not found");

            ForeignKeyFieldName = OdooPropertyAttributes.GetName(ForeignKey)
                ?? throw new ArgumentException($"Foreign key property '{navigation.DeclaringType.Name}.{ForeignKey.Name}' has no [OdooProperty] / [JsonProperty] attribute with odoo field name");

            var foreignKeyType = ForeignKey.PropertyType;
            if (isCollection && foreignKeyType != typeof(long[]))
                throw new ArgumentException($"Foreign key property '{navigation.DeclaringType.Name}.{ForeignKey.Name}' of collection include '{navigation.Name}' must be long[]");
            if (!isCollection && foreignKeyType != typeof(long) && foreignKeyType != typeof(long?))
                throw new ArgumentException($"Foreign key property '{navigation.DeclaringType.Name}.{ForeignKey.Name}' of include '{navigation.Name}' must be long or long?");
        }

        /// <summary>Ids of the related records of one record (empty when the foreign key is not set).</summary>
        public long[] GetIds(object record)
        {
            switch (ForeignKey.GetValue(record))
            {
                case long id:
                    return id > 0 ? new[] { id } : NoIds;
                case long[] ids:
                    return ids;
                default:
                    return NoIds;
            }
        }

        /// <summary>Include has own query (filters, order, skip / take of a collection include).</summary>
        public abstract bool HasQuery { get; }

        /// <summary>
        /// Reads related records with given ids (Odoo <c>search_read</c>), with filters, order and fields of the include query if any.
        /// </summary>
        public abstract Task<OdooResult<IOdooModel[]>> ReadAsync(OdooClient client, long[] ids, OdooContext context, CancellationToken cancellationToken);

        /// <summary>Sets <see cref="Navigation"/> of the records from the read related records (in order returned by <see cref="ReadAsync"/>).</summary>
        public abstract void SetValues(IReadOnlyList<IOdooModel> records, IReadOnlyList<IOdooModel> related);
    }
}
