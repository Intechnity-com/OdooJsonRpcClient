using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Result;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// State of <see cref="OdooQueryBuilder{T}"/>, shared with <see cref="OdooIncludableQueryBuilder{T, TProperty}"/>
    /// returned by Include / ThenInclude, so both build the same query.
    /// </summary>
    internal sealed class OdooQueryBuilderState<T> where T : class, IOdooModel, new()
    {
        public OdooClient Client { get; }
        public OdooQuery<T> Query { get; } = new OdooQuery<T>();
        public OdooContext Context { get; set; }
        public OdooIncludeCollection Includes { get; } = new OdooIncludeCollection();

        public OdooQueryBuilderState(OdooClient client)
        {
            Client = client;
        }

        /// <summary>
        /// Runs <c>search_read</c> on a copy of the query (optionally with smaller limit), so the builder can be reused afterwards,
        /// then loads includes (when <paramref name="loadIncludes"/>).
        /// </summary>
        public Task<OdooResult<T[]>> GetAsync(int? limit, bool loadIncludes, CancellationToken cancellationToken)
        {
            return ReadAsync(CreateQuery(limit), loadIncludes, cancellationToken);
        }

        /// <summary>Copy of the query (optionally with smaller limit), which can be changed without changing the builder.</summary>
        public OdooQuery CreateQuery(int? limit)
        {
            return new OdooQuery
            {
                Filters = Query.Filters,
                ReturnFields = new HashSet<string>(Query.ReturnFields),
                Offset = Query.Offset,
                Order = Query.Order,
                Limit = limit.HasValue && Query.Limit.HasValue ? Math.Min(Query.Limit.Value, limit.Value) : limit ?? Query.Limit
            };
        }

        /// <summary>Runs <c>search_read</c> of the query, then loads includes (when <paramref name="loadIncludes"/>).</summary>
        public async Task<OdooResult<T[]>> ReadAsync(OdooQuery query, bool loadIncludes, CancellationToken cancellationToken)
        {
            var includes = loadIncludes ? Includes : new OdooIncludeCollection();

            // with Select(...) Odoo returns only selected fields - foreign keys of includes are needed too
            if (query.ReturnFields.Count > 0)
                foreach (var include in includes)
                    query.ReturnFields.Add(include.ForeignKeyFieldName);

            var result = await Client.GetAsync<T>(query, Context, cancellationToken).ConfigureAwait(false);
            return await new OdooIncludeLoader(Client, Context).LoadAsync(result, includes, cancellationToken).ConfigureAwait(false);
        }
    }
}
