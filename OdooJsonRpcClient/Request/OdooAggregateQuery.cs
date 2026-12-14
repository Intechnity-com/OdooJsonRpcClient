using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Extensions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Result;

namespace OdooJsonRpcClient.Request
{
    /// <summary>
    /// Aggregates of <see cref="OdooQueryBuilder{T}"/> through Odoo <c>read_group</c> (with <c>lazy=false</c>),
    /// filtered by the query filters and context.
    /// </summary>
    internal static class OdooAggregateQuery
    {
        /// <summary>
        /// Groups records by <paramref name="groupBy"/> (or returns one group of all records when null)
        /// and aggregates <paramref name="field"/> with <paramref name="function"/> (or counts records when null).
        /// </summary>
        public static async Task<OdooResult<OdooGroup<TKey, TValue>[]>> GroupAsync<T, TKey, TValue>(OdooQueryBuilderState<T> state, string groupBy, string field, string function, CancellationToken cancellationToken) where T : class, IOdooModel, new()
        {
            var groupByFields = groupBy != null ? new[] { groupBy } : new string[0];
            // without an aggregate Odoo would aggregate every numeric field - the group field (without date period, e.g. ":month") is enough to count
            var fields = field != null ? new[] { $"{field}:{function}" } : groupByFields.Select(x => x.Split(':')[0]).ToArray();

            var result = await state.Client.ReadGroupAsync(OdooExtensions.GetOdooTableName<T>(), state.Query.Filters, fields, groupByFields, false, state.Context, cancellationToken).ConfigureAwait(false);
            if (result.Failed)
                return OdooResult<OdooGroup<TKey, TValue>[]>.FailedResult(result);

            return result.ToResult(result.Value.Select(group =>
            {
                group.TryGetValue(OdooAggregateFunction.CountKey, out var count);
                object key = null, value = count;
                if (groupBy != null) group.TryGetValue(groupBy, out key);
                if (field != null) group.TryGetValue(field, out value);
                return new OdooGroup<TKey, TValue>(OdooGroupValue.Convert<TKey>(key), OdooGroupValue.Convert<long>(count), OdooGroupValue.Convert<TValue>(value));
            }).ToArray());
        }

        /// <summary>Aggregates <paramref name="field"/> of all matching records with <paramref name="function"/>; no records gives the default value.</summary>
        public static async Task<OdooResult<TValue>> AggregateAsync<T, TValue>(OdooQueryBuilderState<T> state, string field, string function, CancellationToken cancellationToken) where T : class, IOdooModel, new()
        {
            var result = await GroupAsync<T, object, TValue>(state, null, field, function, cancellationToken).ConfigureAwait(false);
            if (result.Failed)
                return OdooResult<TValue>.FailedResult(result);

            var group = result.Value.FirstOrDefault();
            return result.ToResult(group != null && group.Count > 0 ? group.Value : default);
        }
    }
}
