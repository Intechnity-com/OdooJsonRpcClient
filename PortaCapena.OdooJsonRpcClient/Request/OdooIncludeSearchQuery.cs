using System.Collections.Generic;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// <c>search_read</c> of an include: related ids, and filters, order and fields of the include query (if any).
    /// Without <c>Select</c> only fields of the model class are read (<c>SelectSimplifiedModel</c>), or all fields when <paramref name="selectSimplifiedModel"/> is false.
    /// Skip / take are not sent - they apply to every parent record separately (<see cref="OdooInclude{TTarget}.SetValues"/>).
    /// </summary>
    internal sealed class OdooIncludeSearchQuery<TTarget> : OdooQuery where TTarget : IOdooModel, new()
    {
        public OdooIncludeSearchQuery(OdooQuery<TTarget> includeQuery, long[] ids, OdooIncludeCollection children, bool selectSimplifiedModel)
        {
            Filters = new OdooFilter<TTarget>().In(x => x.Id, ids);
            if (selectSimplifiedModel)
                ReturnFields = new OdooQuery<TTarget>().SelectSimplifiedModel().ReturnFields;
            if (includeQuery == null)
                return;

            // top-level domain terms are joined with AND, so the id filter can go before the user filters
            Filters.AddRange(includeQuery.Filters);
            Order = includeQuery.Order;

            if (includeQuery.ReturnFields.Count == 0)
                return;

            // with Select(...) foreign keys of nested includes are needed too
            ReturnFields = new HashSet<string>(includeQuery.ReturnFields);
            foreach (var child in children)
                ReturnFields.Add(child.ForeignKeyFieldName);
        }
    }
}
