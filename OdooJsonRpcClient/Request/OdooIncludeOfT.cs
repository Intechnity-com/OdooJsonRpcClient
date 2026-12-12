using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Extensions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Result;

namespace OdooJsonRpcClient.Request
{
    /// <summary>
    /// Include of related records of model <typeparamref name="TTarget"/>: one record (many2one) or a collection (one2many / many2many).
    /// </summary>
    internal sealed class OdooInclude<TTarget> : OdooInclude where TTarget : IOdooModel, new()
    {
        private readonly bool _isCollection;
        private readonly OdooQuery<TTarget> _query;
        private readonly bool _selectSimplifiedModel;

        private OdooInclude(PropertyInfo navigation, bool isCollection, OdooQuery<TTarget> query, bool selectSimplifiedModel) : base(navigation, isCollection)
        {
            _isCollection = isCollection;
            _query = query;
            _selectSimplifiedModel = selectSimplifiedModel;

            if (isCollection && !navigation.PropertyType.IsAssignableFrom(typeof(TTarget[])) && !navigation.PropertyType.IsAssignableFrom(typeof(List<TTarget>)))
                throw new ArgumentException($"Collection include '{navigation.DeclaringType.Name}.{navigation.Name}' must be {typeof(TTarget).Name}[] or a collection interface / List of {typeof(TTarget).Name}");
        }

        /// <summary>Include of one related record, e.g. <c>x =&gt; x.Partner</c>.</summary>
        public static OdooInclude<TTarget> Reference(LambdaExpression navigation, bool selectSimplifiedModel)
            => new OdooInclude<TTarget>(OdooExpressionMapper.GetNavigationProperty(navigation), false, null, selectSimplifiedModel);

        /// <summary>Include of related records collection, e.g. <c>x =&gt; x.InvoiceLines</c>.</summary>
        public static OdooInclude<TTarget> Collection(LambdaExpression navigation, bool selectSimplifiedModel)
            => new OdooInclude<TTarget>(OdooExpressionMapper.GetNavigationProperty(navigation), true, null, selectSimplifiedModel);

        /// <summary>Include of related records collection filtered by a query, e.g. <c>x =&gt; x.InvoiceLines, q =&gt; q.Take(5)</c>.</summary>
        public static OdooInclude<TTarget> Collection(LambdaExpression navigation, Func<OdooQuery<TTarget>, OdooQuery<TTarget>> query, bool selectSimplifiedModel)
        {
            if (query == null) throw new ArgumentNullException(nameof(query));
            var includeQuery = query(new OdooQuery<TTarget>()) ?? throw new ArgumentException("Include query returned null", nameof(query));
            return new OdooInclude<TTarget>(OdooExpressionMapper.GetNavigationProperty(navigation), true, includeQuery, selectSimplifiedModel);
        }

        public override bool HasQuery => _query != null;

        public override async Task<OdooResult<IOdooModel[]>> ReadAsync(OdooClient client, long[] ids, OdooContext context, CancellationToken cancellationToken)
        {
            // search_read (not read): records without access are skipped instead of failing the whole query;
            // active_test off: archived records referenced by foreign keys are returned too (like many2one values of the main query)
            var includeContext = new OdooContext(context ?? client.Config.Context) { [OdooContextKey.ActiveTest] = false };
            var result = await client.GetAsync<TTarget>(new OdooIncludeSearchQuery<TTarget>(_query, ids, Children, _selectSimplifiedModel), includeContext, cancellationToken).ConfigureAwait(false);

            return result.Succeed
                ? result.ToResult(result.Value.Cast<IOdooModel>().ToArray())
                : OdooResult<IOdooModel[]>.FailedResult(result);
        }

        public override bool CanReadWithSpecification =>
            (_query == null || (_query.Filters.Count == 0 && _query.Offset == null))
            && (_selectSimplifiedModel || _query?.ReturnFields.Count > 0)
            && Children.All(x => x.CanReadWithSpecification);

        public override JObject GetSpecification()
        {
            var fields = _query?.ReturnFields.Count > 0 ? _query.ReturnFields : new OdooQuery<TTarget>().SelectSimplifiedModel().ReturnFields;
            var specification = new JObject { [OdooArgument.Fields] = OdooWebSearchRead.GetFieldsSpecification(fields, Children) };
            // order / limit of x2many apply to every record separately - like Skip / Take of SetValues
            if (_isCollection && !string.IsNullOrWhiteSpace(_query?.Order))
                specification[OdooArgument.Order] = _query.Order;
            if (_isCollection && _query?.Limit != null)
                specification[OdooArgument.Limit] = _query.Limit;
            return specification;
        }

        public override object ReadNavigation(JObject record)
        {
            var value = record[ForeignKeyFieldName];
            if (!_isCollection)
            {
                if (!(value is JObject related))
                    return null;
                record[ForeignKeyFieldName] = related[OdooArgument.Id];
                return OdooWebSearchRead.ToModel<TTarget>(related, Children);
            }

            var values = value as JArray ?? new JArray();
            record[ForeignKeyFieldName] = new JArray(values.Select(x => x is JObject item ? item[OdooArgument.Id] : x));

            // with limit Odoo returns all related ids, only the first ones with fields
            var items = values.OfType<JObject>()
                .Take(_query?.Limit ?? int.MaxValue)
                .Select(x => OdooWebSearchRead.ToModel<TTarget>(x, Children))
                .ToArray();
            return Navigation.PropertyType.IsAssignableFrom(typeof(TTarget[])) ? (object)items : items.ToList();
        }

        public override void SetValues(IReadOnlyList<IOdooModel> records, IReadOnlyList<IOdooModel> related)
        {
            // position of related record in the read result: order of the include query
            var positionById = new Dictionary<long, int>();
            for (var i = 0; i < related.Count; i++)
                positionById[related[i].Id] = i;

            foreach (var record in records)
            {
                var ids = GetIds(record).Where(positionById.ContainsKey);
                if (_query != null)
                    ids = ids.Distinct().OrderBy(id => positionById[id]).Skip(_query.Offset ?? 0).Take(_query.Limit ?? int.MaxValue);

                var items = ids.Select(id => (TTarget)related[positionById[id]]).ToArray();

                if (!_isCollection)
                    Navigation.SetValue(record, items.FirstOrDefault());
                else if (Navigation.PropertyType.IsAssignableFrom(typeof(TTarget[])))
                    Navigation.SetValue(record, items);
                else
                    Navigation.SetValue(record, items.ToList());
            }
        }
    }
}
