using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Extensions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Result;

namespace OdooJsonRpcClient.Request
{
    /// <summary>
    /// Reads records with their includes in one Odoo <c>web_search_read</c> request (Odoo 17+): related records are described
    /// in <c>specification</c> (<c>{"partner_id": {"fields": {"name": {}}}}</c>) and come nested in the records.
    /// </summary>
    internal static class OdooWebSearchRead
    {
        private static readonly JsonSerializer Serializer = JsonSerializer.Create(OdooJsonSettings.Response);

        /// <summary>Includes can be read with <c>specification</c>: no include filters / skip and known fields (see <see cref="OdooInclude.CanReadWithSpecification"/>).</summary>
        public static bool CanRead(OdooIncludeCollection includes)
        {
            return includes.Count > 0 && includes.All(x => x.CanReadWithSpecification);
        }

        public static async Task<OdooResult<T[]>> ReadAsync<T>(OdooClient client, OdooQuery query, OdooIncludeCollection includes, OdooContext context, CancellationToken cancellationToken) where T : IOdooModel, new()
        {
            // without Select fields of the model class are read - other fields are not mapped to T anyway
            var fields = query.ReturnFields.Count > 0 ? query.ReturnFields : new OdooQuery<T>().SelectSimplifiedModel().ReturnFields;
            var kwargs = new Dictionary<string, object>
            {
                [OdooArgument.Domain] = query.Filters != null ? query.Filters.ToArray() : new object[0],
                [OdooArgument.Specification] = GetFieldsSpecification(fields, includes),
            };
            if (query.Offset != null) kwargs[OdooArgument.Offset] = query.Offset;
            if (query.Limit != null) kwargs[OdooArgument.Limit] = query.Limit;
            if (!string.IsNullOrWhiteSpace(query.Order)) kwargs[OdooArgument.Order] = query.Order;

            var result = await client.CallMethodAsync<JObject>(OdooExtensions.GetOdooTableName<T>(), OdooOperation.WebSearchRead, new object[0], kwargs, context, cancellationToken).ConfigureAwait(false);
            if (result.Failed)
                return OdooResult<T[]>.FailedResult(result);

            var records = result.Value?[OdooArgument.Records] as JArray ?? new JArray();
            return result.ToResult(records.OfType<JObject>().Select(x => ToModel<T>(x, includes)).ToArray());
        }

        /// <summary><c>{"name": {}, "partner_id": {"fields": {...}}}</c> - fields, and foreign keys of includes with specification of related records.</summary>
        public static JObject GetFieldsSpecification(IEnumerable<string> fields, OdooIncludeCollection includes)
        {
            var specification = new JObject();
            foreach (var field in fields)
                specification[field] = new JObject();
            foreach (var include in includes)
                specification[include.ForeignKeyFieldName] = include.GetSpecification();
            return specification;
        }

        /// <summary>Model from a record with nested related records: navigation properties get the related records, foreign keys their ids.</summary>
        public static TModel ToModel<TModel>(JObject record, OdooIncludeCollection includes)
        {
            var navigations = includes.Select(x => x.ReadNavigation(record)).ToArray();
            var model = record.ToObject<TModel>(Serializer);
            for (var i = 0; i < includes.Count; i++)
                includes[i].Navigation.SetValue(model, navigations[i]);
            return model;
        }
    }
}
