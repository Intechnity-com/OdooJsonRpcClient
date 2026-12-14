using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Extensions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Result;

namespace OdooJsonRpcClient.Request
{
    /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooQueryBuilder"]/*'/>
    public class OdooQueryBuilder<T> where T : class, IOdooModel, new()
    {
        internal readonly OdooQueryBuilderState<T> State;

        internal OdooQueryBuilder(OdooClient odooClient) : this(new OdooQueryBuilderState<T>(odooClient))
        {
        }

        internal OdooQueryBuilder(OdooQueryBuilderState<T> state)
        {
            State = state;
        }

        #region Select

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Select.Selector"]/*'/>
        public OdooQueryBuilder<T> Select(Func<T, object> selector)
        {
            State.Query.Select(selector);
            return this;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Select.Fields"]/*'/>
        public OdooQueryBuilder<T> Select(params string[] fields)
        {
            State.Query.Select(fields);
            return this;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="SelectSimplifiedModel"]/*'/>
        public OdooQueryBuilder<T> SelectSimplifiedModel()
        {
            State.Query.SelectSimplifiedModel();
            return this;
        }

        #endregion

        #region Where
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.Filter"]/*'/>
        public OdooQueryBuilder<T> Where(OdooFilter filter)
        {
            State.Query.Where(filter);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.Expression"]/*'/>
        public OdooQueryBuilder<T> Where(Expression<Func<T, object>> expression, OdooOperator odooOperator, object value)
        {
            State.Query.Where(expression, odooOperator, value);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.Predicate"]/*'/>
        public OdooQueryBuilder<T> Where(Expression<Func<T, bool>> predicate)
        {
            State.Query.Where(predicate);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.ForeignKeyLevel1"]/*'/>
        public OdooQueryBuilder<T> Where<TForeignKeyLevel1>(Expression<Func<T, long>> expression, Expression<Func<TForeignKeyLevel1, object>> expressionForeignKeyLevel1, OdooOperator odooOperator, object value) where TForeignKeyLevel1 : IOdooModel, new()
        {
            State.Query.Where(expression, expressionForeignKeyLevel1, odooOperator, value);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.ForeignKeyLevel1"]/*'/>
        public OdooQueryBuilder<T> Where<TForeignKeyLevel1>(Expression<Func<T, long?>> expression, Expression<Func<TForeignKeyLevel1, object>> expressionForeignKeyLevel1, OdooOperator odooOperator, object value) where TForeignKeyLevel1 : IOdooModel, new()
        {
            State.Query.Where(expression, expressionForeignKeyLevel1, odooOperator, value);
            return this;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.ForeignKeyLevel2"]/*'/>
        public OdooQueryBuilder<T> Where<TForeignKeyLevel1, TForeignKeyLevel2>(Expression<Func<T, long>> expression, Expression<Func<TForeignKeyLevel1, long>> expressionForeignKeyLevel1, Expression<Func<TForeignKeyLevel2, object>> expressionForeignKeyLevel2, OdooOperator odooOperator, object value) where TForeignKeyLevel1 : IOdooModel, new() where TForeignKeyLevel2 : IOdooModel, new()
        {
            State.Query.Where(expression, expressionForeignKeyLevel1, expressionForeignKeyLevel2, odooOperator, value);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.ForeignKeyLevel2"]/*'/>
        public OdooQueryBuilder<T> Where<TForeignKeyLevel1, TForeignKeyLevel2>(Expression<Func<T, long?>> expression, Expression<Func<TForeignKeyLevel1, long?>> expressionForeignKeyLevel1, Expression<Func<TForeignKeyLevel2, object>> expressionForeignKeyLevel2, OdooOperator odooOperator, object value) where TForeignKeyLevel1 : IOdooModel, new() where TForeignKeyLevel2 : IOdooModel, new()
        {
            State.Query.Where(expression, expressionForeignKeyLevel1, expressionForeignKeyLevel2, odooOperator, value);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.ForeignKeyLevel2"]/*'/>
        public OdooQueryBuilder<T> Where<TForeignKeyLevel1, TForeignKeyLevel2>(Expression<Func<T, long>> expression, Expression<Func<TForeignKeyLevel1, long?>> expressionForeignKeyLevel1, Expression<Func<TForeignKeyLevel2, object>> expressionForeignKeyLevel2, OdooOperator odooOperator, object value) where TForeignKeyLevel1 : IOdooModel, new() where TForeignKeyLevel2 : IOdooModel, new()
        {
            State.Query.Where(expression, expressionForeignKeyLevel1, expressionForeignKeyLevel2, odooOperator, value);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Where.ForeignKeyLevel2"]/*'/>
        public OdooQueryBuilder<T> Where<TForeignKeyLevel1, TForeignKeyLevel2>(Expression<Func<T, long?>> expression, Expression<Func<TForeignKeyLevel1, long>> expressionForeignKeyLevel1, Expression<Func<TForeignKeyLevel2, object>> expressionForeignKeyLevel2, OdooOperator odooOperator, object value) where TForeignKeyLevel1 : IOdooModel, new() where TForeignKeyLevel2 : IOdooModel, new()
        {
            State.Query.Where(expression, expressionForeignKeyLevel1, expressionForeignKeyLevel2, odooOperator, value);
            return this;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ById"]/*'/>
        public OdooQueryBuilder<T> ById(long id)
        {
            State.Query.ById(id);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ByIds"]/*'/>
        public OdooQueryBuilder<T> ByIds(params long[] ids)
        {
            State.Query.ByIds(ids);
            return this;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="WithContext"]/*'/>
        public OdooQueryBuilder<T> WithContext(OdooContext context)
        {
            State.Context = new OdooContext(context);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="WithContext.KeyValue"]/*'/>
        public OdooQueryBuilder<T> WithContext(string key, object value)
        {
            if (State.Context == null) State.Context = new OdooContext();
            State.Context[key] = value;
            return this;
        }

        #endregion

        #region Skip

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Take"]/*'/>
        public OdooQueryBuilder<T> Take(int limit)
        {
            State.Query.Take(limit);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Skip"]/*'/>
        public OdooQueryBuilder<T> Skip(int offset)
        {
            State.Query.Skip(offset);
            return this;
        }

        #endregion

        #region Order

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OrderBy"]/*'/>
        public OdooQueryBuilder<T> OrderBy(Expression<Func<T, object>> expression)
        {
            State.Query.OrderBy(expression);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OrderByDescending"]/*'/>
        public OdooQueryBuilder<T> OrderByDescending(Expression<Func<T, object>> expression)
        {
            State.Query.OrderByDescending(expression);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ThenOrderBy"]/*'/>
        public OdooQueryBuilder<T> ThenOrderBy(Expression<Func<T, object>> expression)
        {
            State.Query.ThenOrderBy(expression);
            return this;
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ThenOrderByDescending"]/*'/>
        public OdooQueryBuilder<T> ThenOrderByDescending(Expression<Func<T, object>> expression)
        {
            State.Query.ThenOrderByDescending(expression);
            return this;
        }

        #endregion

        #region Include

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Include.Reference"]/*'/>
        public OdooIncludableQueryBuilder<T, TProperty> Include<TProperty>(Expression<Func<T, TProperty>> navigation, bool selectSimplifiedModel = true) where TProperty : IOdooModel, new()
        {
            var include = State.Includes.GetOrAdd(OdooInclude<TProperty>.Reference(navigation, selectSimplifiedModel));
            return new OdooIncludableQueryBuilder<T, TProperty>(State, include);
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Include.Collection"]/*'/>
        public OdooIncludableQueryBuilder<T, TProperty> Include<TProperty>(Expression<Func<T, IEnumerable<TProperty>>> navigation, bool selectSimplifiedModel = true) where TProperty : IOdooModel, new()
        {
            var include = State.Includes.GetOrAdd(OdooInclude<TProperty>.Collection(navigation, selectSimplifiedModel));
            return new OdooIncludableQueryBuilder<T, TProperty>(State, include);
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="Include.CollectionQuery"]/*'/>
        public OdooIncludableQueryBuilder<T, TProperty> Include<TProperty>(Expression<Func<T, IEnumerable<TProperty>>> navigation, Func<OdooQuery<TProperty>, OdooQuery<TProperty>> query, bool selectSimplifiedModel = true) where TProperty : IOdooModel, new()
        {
            var include = State.Includes.GetOrAdd(OdooInclude<TProperty>.Collection(navigation, query, selectSimplifiedModel));
            return new OdooIncludableQueryBuilder<T, TProperty>(State, include);
        }

        #endregion

        #region Aggregate

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="GroupBy"]/*'/>
        public OdooGroupQueryBuilder<T, TKey> GroupBy<TKey>(Expression<Func<T, TKey>> key)
        {
            return new OdooGroupQueryBuilder<T, TKey>(State, OdooExpressionMapper.GetOdooPropertyName<T>(key));
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="GroupBy.DateGroup"]/*'/>
        public OdooGroupQueryBuilder<T, string> GroupBy<TKey>(Expression<Func<T, TKey>> key, OdooDateGroup dateGroup)
        {
            var field = OdooExpressionMapper.GetOdooPropertyName<T>(key);
            return new OdooGroupQueryBuilder<T, string>(State, $"{field}:{dateGroup.OdooValue()}");
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="SumAsync"]/*'/>
        public Task<OdooResult<TValue>> SumAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.AggregateAsync<T, TValue>(State, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Sum, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="AverageAsync"]/*'/>
        public Task<OdooResult<TValue>> AverageAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.AggregateAsync<T, TValue>(State, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Average, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="MinAsync"]/*'/>
        public Task<OdooResult<TValue>> MinAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.AggregateAsync<T, TValue>(State, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Min, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="MaxAsync"]/*'/>
        public Task<OdooResult<TValue>> MaxAsync<TValue>(Expression<Func<T, TValue>> field, CancellationToken cancellationToken = default)
        {
            return OdooAggregateQuery.AggregateAsync<T, TValue>(State, OdooExpressionMapper.GetOdooPropertyName<T>(field), OdooAggregateFunction.Max, cancellationToken);
        }

        #endregion

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ToListAsync"]/*'/>
        public Task<OdooResult<T[]>> ToListAsync(CancellationToken cancellationToken = default)
        {
            return State.GetAsync(null, true, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="FirstAsync"]/*'/>
        public async Task<OdooResult<T>> FirstAsync(CancellationToken cancellationToken = default)
        {
            var result = await State.GetAsync(1, true, cancellationToken).ConfigureAwait(false);
            return result.Succeed ? result.ToResult(result.Value.First()) : OdooResult<T>.FailedResult(result);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="FirstOrDefaultAsync"]/*'/>
        public async Task<OdooResult<T>> FirstOrDefaultAsync(CancellationToken cancellationToken = default)
        {
            var result = await State.GetAsync(1, true, cancellationToken).ConfigureAwait(false);
            return result.Succeed ? result.ToResult(result.Value.FirstOrDefault()) : OdooResult<T>.FailedResult(result);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="SingleAsync"]/*'/>
        public async Task<OdooResult<T>> SingleAsync(CancellationToken cancellationToken = default)
        {
            var result = await State.GetAsync(2, true, cancellationToken).ConfigureAwait(false);
            return result.Succeed ? result.ToResult(result.Value.Single()) : OdooResult<T>.FailedResult(result);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="CountAsync"]/*'/>
        public Task<OdooResult<long>> CountAsync(CancellationToken cancellationToken = default)
        {
            return State.Client.GetCountAsync<T>(State.Query, State.Context, cancellationToken);
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="AsAsyncEnumerable"]/*'/>
        public async IAsyncEnumerable<T> AsAsyncEnumerable(int pageSize = 100, [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            if (pageSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(pageSize), pageSize, "Page size must be greater than 0.");

            // without own order pages go by id (id > last id), so records added or removed meanwhile do not shift pages
            var byId = string.IsNullOrWhiteSpace(State.Query.Order);
            var remaining = State.Query.Limit;
            var offset = State.Query.Offset ?? 0;
            long? lastId = null;

            while (remaining != 0)
            {
                var query = State.CreateQuery(Math.Min(pageSize, remaining ?? int.MaxValue));
                query.Offset = offset;
                if (byId)
                {
                    query.Order = "id ASC";
                    if (lastId.HasValue)
                    {
                        query.Filters = new OdooFilter();
                        query.Filters.AddRange(State.Query.Filters);
                        query.Filters.Add(new object[] { OdooArgument.Id, OdooOperator.GreaterThan.Description(), lastId.Value });
                        query.Offset = null;
                    }
                }

                var page = await State.ReadAsync(query, true, cancellationToken).ConfigureAwait(false);
                // the client returns cancellation as a failed result - a stream throws it like other async streams
                cancellationToken.ThrowIfCancellationRequested();
                if (page.Failed)
                    throw new OdooRequestException(page.Error);

                foreach (var item in page.Value)
                    yield return item;

                if (page.Value.Length < query.Limit)
                    yield break;

                offset += page.Value.Length;
                remaining -= page.Value.Length;
                lastId = page.Value.Last().Id;
            }
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="AnyAsync"]/*'/>
        public async Task<OdooResult<bool>> AnyAsync(CancellationToken cancellationToken = default)
        {
            var result = await State.GetAsync(1, false, cancellationToken).ConfigureAwait(false);
            return result.Succeed ? result.ToResult(result.Value.Any()) : OdooResult<bool>.FailedResult(result);
        }
    }
}
