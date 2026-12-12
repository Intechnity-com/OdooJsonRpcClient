using System;
using System.Linq;
using System.Linq.Expressions;
using OdooJsonRpcClient.Attributes;
using OdooJsonRpcClient.Converters;
using OdooJsonRpcClient.Models;

namespace OdooJsonRpcClient.Extensions
{
    public static class OdooAttributesModelExtensions
    {
        public static string OdooTableName(this IOdooAttributesModel model)
        {
            if (!(model.GetType().GetCustomAttributes(typeof(OdooTableAttribute), true).FirstOrDefault() is OdooTableAttribute attribute))
                throw new ArgumentException($"Missing attribute '{nameof(OdooTableAttribute)}' for model '{model.GetType().Name}'");
            return attribute.Name;
        }

        public static string OdooPropertyName<T>(this T model, string name) where T : IOdooAttributesModel
        {
            return OdooExtensions.GetOdooPropertyName<T>(name);
        }

        public static string OdooPropertyName<T>(this T model, Expression<Func<T, object>> expression) where T : IOdooAttributesModel
        {
            return OdooExpressionMapper.GetOdooPropertyName(expression);
        }
    }
}