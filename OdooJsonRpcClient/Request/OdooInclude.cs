using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Result;

namespace OdooJsonRpcClient.Request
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

            ForeignKey = OdooPropertyAttributes.GetForeignKey(navigation);
            if (!navigation.CanWrite)
                throw new ArgumentException($"Property '{navigation.DeclaringType.Name}.{navigation.Name}' has no setter");

            ForeignKeyFieldName = OdooPropertyAttributes.GetRequiredName(ForeignKey);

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

        /// <summary>
        /// Include (and nested includes) can be read in <c>web_search_read</c> <c>specification</c>: its query has no filters and no skip,
        /// which <c>specification</c> does not support, and fields are known (selected or of the model class).
        /// </summary>
        public abstract bool CanReadWithSpecification { get; }

        /// <summary><c>specification</c> of the related records: <c>{"fields": {...}, "order": "...", "limit": n}</c>.</summary>
        public abstract JObject GetSpecification();

        /// <summary>
        /// Related records nested in <paramref name="record"/> read by <c>web_search_read</c> (value for <see cref="Navigation"/>);
        /// replaces them in the record with their ids, so the foreign key is mapped as from <c>search_read</c>.
        /// </summary>
        public abstract object ReadNavigation(JObject record);
    }
}
