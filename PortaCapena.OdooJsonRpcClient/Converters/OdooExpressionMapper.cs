using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using PortaCapena.OdooJsonRpcClient.Attributes;
using PortaCapena.OdooJsonRpcClient.Extensions;
using PortaCapena.OdooJsonRpcClient.Models;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    public static class OdooExpressionMapper
    {
        /// <summary>
        /// Returns odoo field name (value of <c>[OdooProperty]</c> / <c>[JsonProperty]</c>) of property selected by expression, e.g. <c>x => x.PartnerId</c> gives <c>partner_id</c>.
        /// </summary>
        internal static string GetOdooPropertyName<T>(LambdaExpression expression) where T : IOdooAtributtesModel
        {
            var propertyName = GetPropertyName(expression);
            if (propertyName == null)
                throw new ArgumentException($"Expression '{expression}' must select a property of '{typeof(T).Name}', e.g. x => x.Name", nameof(expression));

            var odooName = OdooExtensions.GetOdooPropertyName<T>(propertyName);
            if (odooName == null)
                throw new ArgumentException($"Property '{typeof(T).Name}.{propertyName}' has no [OdooProperty] / [JsonProperty] attribute with odoo field name", nameof(expression));

            return odooName;
        }

        internal static string GetOdooPropertyName<T>(Expression<Func<T, object>> expression) where T : IOdooAtributtesModel
        {
            return GetOdooPropertyName<T>((LambdaExpression)expression);
        }

        /// <summary>
        /// Returns odoo field path of property selected by expression, also through navigation properties with <c>[OdooInclude]</c>:
        /// <c>x =&gt; x.Name</c> gives <c>name</c>, <c>x =&gt; x.Partner.Country.Code</c> gives <c>partner_id.country_id.code</c>.
        /// </summary>
        internal static string GetOdooPropertyPath<T>(LambdaExpression expression) where T : IOdooAtributtesModel
        {
            return GetOdooPropertyPath(expression);
        }

        /// <summary>Same as <see cref="GetOdooPropertyPath{T}(LambdaExpression)"/> for a model known only from the expression parameter.</summary>
        internal static string GetOdooPropertyPath(LambdaExpression expression)
        {
            // walks from the selected property back to the parameter: x.Partner.Country.Code -> Code, Country, Partner
            var fields = new List<string>();
            var body = Unwrap(expression.Body);
            while (body is MemberExpression member && member.Member is PropertyInfo selected)
            {
                var owner = Unwrap(member.Expression);
                // in generic code x => x.Id selects IOdooModel.Id - attributes are on the property of the actual model type
                var property = owner.Type.GetProperties().FirstOrDefault(x => x.Name == selected.Name) ?? selected;

                var isNavigation = property.IsDefined(typeof(OdooIncludeAttribute));
                if (!isNavigation && fields.Count > 0)
                    throw new ArgumentException($"Property '{owner.Type.Name}.{property.Name}' in '{expression}' must be a navigation property with [OdooInclude]", nameof(expression));

                fields.Insert(0, OdooPropertyAttributes.GetRequiredName(isNavigation ? OdooPropertyAttributes.GetForeignKey(property) : property));
                body = owner;
            }

            if (fields.Count == 0 || !(body is ParameterExpression))
                throw new ArgumentException($"Expression '{expression}' must select a property of '{expression.Parameters[0].Type.Name}', e.g. x => x.Name or x => x.Partner.Name", nameof(expression));

            return string.Join(".", fields);
        }

        internal static string GetOdooPropertyPath<T>(Expression<Func<T, object>> expression) where T : IOdooAtributtesModel
        {
            return GetOdooPropertyPath<T>((LambdaExpression)expression);
        }

        /// <summary>
        /// Returns .NET property name selected by expression (also through a boxing/nullable conversion), or null.
        /// </summary>
        internal static string GetPropertyName(LambdaExpression expression)
        {
            return (Unwrap(expression.Body) as MemberExpression)?.Member.Name;
        }

        /// <summary>
        /// Navigation property of an Include / ThenInclude expression, e.g. <c>x =&gt; x.Partner</c>.
        /// </summary>
        internal static PropertyInfo GetNavigationProperty(LambdaExpression navigation)
        {
            if (Unwrap(navigation.Body) is MemberExpression member && member.Member is PropertyInfo property && member.Expression == navigation.Parameters[0])
                return property;

            throw new ArgumentException($"Include expects a navigation property of the model, e.g. x => x.Partner (got '{navigation}')", nameof(navigation));
        }

        /// <summary>
        /// Removes type conversions added by the compiler, e.g. boxing in <c>x =&gt; (object)x.Id</c>
        /// or the interface cast of a generic model in <c>((IOdooModel)x).Id</c>.
        /// </summary>
        internal static Expression Unwrap(Expression expression)
        {
            while (expression is UnaryExpression unary && (unary.NodeType == ExpressionType.Convert || unary.NodeType == ExpressionType.ConvertChecked))
                expression = unary.Operand;
            return expression;
        }
    }
}
