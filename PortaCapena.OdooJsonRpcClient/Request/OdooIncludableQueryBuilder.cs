using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="OdooIncludableQueryBuilder"]/*'/>
    public class OdooIncludableQueryBuilder<T, TProperty> : OdooQueryBuilder<T> where T : class, IOdooModel, new() where TProperty : IOdooModel, new()
    {
        private readonly OdooInclude _include;

        internal OdooIncludableQueryBuilder(OdooQueryBuilderState<T> state, OdooInclude include) : base(state)
        {
            _include = include;
        }

        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ThenInclude.Reference"]/*'/>
        public OdooIncludableQueryBuilder<T, TNext> ThenInclude<TNext>(Expression<Func<TProperty, TNext>> navigation, bool selectSimplifiedModel = true) where TNext : IOdooModel, new()
        {
            var include = _include.Children.GetOrAdd(OdooInclude<TNext>.Reference(navigation, selectSimplifiedModel));
            return new OdooIncludableQueryBuilder<T, TNext>(State, include);
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ThenInclude.Collection"]/*'/>
        public OdooIncludableQueryBuilder<T, TNext> ThenInclude<TNext>(Expression<Func<TProperty, IEnumerable<TNext>>> navigation, bool selectSimplifiedModel = true) where TNext : IOdooModel, new()
        {
            var include = _include.Children.GetOrAdd(OdooInclude<TNext>.Collection(navigation, selectSimplifiedModel));
            return new OdooIncludableQueryBuilder<T, TNext>(State, include);
        }
        /// <include file='../Docs/OdooQuery.xml' path='docs/member[@name="ThenInclude.CollectionQuery"]/*'/>
        public OdooIncludableQueryBuilder<T, TNext> ThenInclude<TNext>(Expression<Func<TProperty, IEnumerable<TNext>>> navigation, Func<OdooQuery<TNext>, OdooQuery<TNext>> query, bool selectSimplifiedModel = true) where TNext : IOdooModel, new()
        {
            var include = _include.Children.GetOrAdd(OdooInclude<TNext>.Collection(navigation, query, selectSimplifiedModel));
            return new OdooIncludableQueryBuilder<T, TNext>(State, include);
        }
    }
}
