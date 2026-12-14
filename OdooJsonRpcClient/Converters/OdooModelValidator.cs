using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Consts;
using OdooJsonRpcClient.Extensions;
using OdooJsonRpcClient.Models;
using OdooJsonRpcClient.Result;

namespace OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Compares a model class with field definitions of the Odoo model (<c>fields_get</c>): missing fields,
    /// property types not matching Odoo field types and enum values missing in selections.
    /// </summary>
    internal static class OdooModelValidator
    {
        /// <summary>.NET property types (without <see cref="Nullable{T}"/>) allowed for Odoo field types; other Odoo types are not checked.</summary>
        private static readonly Dictionary<string, Type[]> TypesByOdooType = new Dictionary<string, Type[]>
        {
            [OdooFieldType.Char] = new[] { typeof(string) },
            [OdooFieldType.Text] = new[] { typeof(string) },
            [OdooFieldType.Html] = new[] { typeof(string) },
            [OdooFieldType.Binary] = new[] { typeof(string) },
            [OdooFieldType.Selection] = new[] { typeof(string) },
            [OdooFieldType.Boolean] = new[] { typeof(bool) },
            [OdooFieldType.Integer] = new[] { typeof(int), typeof(long), typeof(short) },
            [OdooFieldType.Float] = new[] { typeof(double), typeof(decimal), typeof(float) },
            [OdooFieldType.Monetary] = new[] { typeof(double), typeof(decimal), typeof(float) },
            [OdooFieldType.Date] = new[] { typeof(DateTime), typeof(DateTimeOffset) },
            [OdooFieldType.Datetime] = new[] { typeof(DateTime), typeof(DateTimeOffset) },
            [OdooFieldType.Many2One] = new[] { typeof(long), typeof(int) },
            [OdooFieldType.One2Many] = new[] { typeof(long[]), typeof(int[]), typeof(List<long>), typeof(List<int>) },
            [OdooFieldType.Many2Many] = new[] { typeof(long[]), typeof(int[]), typeof(List<long>), typeof(List<int>) },
        };

        /// <summary>Reads field definitions of the model table and returns found problems (empty when the model matches).</summary>
        public static async Task<OdooResult<string[]>> ValidateAsync<T>(OdooClient client, CancellationToken cancellationToken) where T : IOdooModel, new()
        {
            var tableName = OdooExtensions.GetOdooTableName<T>();
            var fields = await client.GetModelAsync(tableName, new[] { OdooArgument.Type, OdooArgument.Selection }, cancellationToken).ConfigureAwait(false);
            if (fields.Failed)
                return OdooResult<string[]>.FailedResult(fields);

            return fields.ToResult(Validate(typeof(T), tableName, fields.Value));
        }

        /// <summary>Problems of <paramref name="modelType"/> properties with Odoo field names compared with <paramref name="fields"/> of <paramref name="tableName"/>.</summary>
        public static string[] Validate(Type modelType, string tableName, Dictionary<string, OdooPropertyInfo> fields)
        {
            var problems = new List<string>();
            foreach (var property in modelType.GetProperties())
            {
                var name = OdooPropertyAttributes.GetName(property);
                if (name == null || OdooPropertyAttributes.IsIgnored(property))
                    continue;

                if (!fields.TryGetValue(name, out var field))
                {
                    problems.Add($"{modelType.Name}.{property.Name}: field '{name}' does not exist in '{tableName}'.");
                    continue;
                }

                var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                if (type.IsEnum && field.Type == OdooFieldType.Selection)
                {
                    var keys = field.Selection?.Select(x => x.FirstOrDefault()).ToArray() ?? new string[0];
                    var missing = type.GetFields(BindingFlags.Public | BindingFlags.Static)
                        .Select(OdooEnumValue.Find)
                        .Where(x => x != null && !keys.Contains(x));
                    problems.AddRange(missing.Select(x => $"{modelType.Name}.{property.Name}: value '{x}' of enum '{type.Name}' is not in selection of '{name}'."));
                    continue;
                }

                if (TypesByOdooType.TryGetValue(field.Type ?? string.Empty, out var allowed) && !allowed.Contains(type))
                    problems.Add($"{modelType.Name}.{property.Name}: type '{type.Name}' does not match Odoo type '{field.Type}' of '{name}'.");
            }

            return problems.ToArray();
        }
    }
}
