using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Converters;
using PortaCapena.OdooJsonRpcClient.Models;
using PortaCapena.OdooJsonRpcClient.Result;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooGroupQueryBuilder"]/*'/>
    public class OdooGroupQueryBuilder<T, TKey> where T : class, IOdooModel, new()
    {
        private readonly OdooQueryBuilderState<T> _state;
        private readonly string _groupBy;

        internal OdooGroupQueryBuilder(OdooQueryBuilderState<T> state, string groupBy)
        {
            _state = state;
            _groupBy = groupBy;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Group.CountAsync"]/*'/>
        public Task<OdooResult<OdooGroup<TKey, long>[]>> CountAsync(CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.GroupAsync<T, TKey, long>(_state, _groupBy, null, null, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Group.SumAsync"]/*'/>
        public Task<OdooResult<OdooGroup<TKey, TValue>[]>> SumAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.GroupAsync<T, TKey, TValue>(_state, _groupBy, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Sum, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Group.AverageAsync"]/*'/>
        public Task<OdooResult<OdooGroup<TKey, TValue>[]>> AverageAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.GroupAsync<T, TKey, TValue>(_state, _groupBy, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Average, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Group.MinAsync"]/*'/>
        public Task<OdooResult<OdooGroup<TKey, TValue>[]>> MinAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.GroupAsync<T, TKey, TValue>(_state, _groupBy, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Min, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Group.MaxAsync"]/*'/>
        public Task<OdooResult<OdooGroup<TKey, TValue>[]>> MaxAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.GroupAsync<T, TKey, TValue>(_state, _groupBy, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Max, cancellationToken);
        }
    }
}
