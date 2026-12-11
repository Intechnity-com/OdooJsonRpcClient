using System;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;
using PortaCapena.OdooJsonRpcClient.Consts;
using PortaCapena.OdooJsonRpcClient.Extensions;
using PortaCapena.OdooJsonRpcClient.Request;

namespace PortaCapena.OdooJsonRpcClient.Converters
{
    /// <summary>
    /// Translates a C# condition into an Odoo domain, e.g.
    /// <c>x =&gt; x.Name == "A" || x.Amount &gt; 100</c> gives <c>["|", ["name", "=", "A"], ["amount", "&gt;", 100]]</c>.
    /// </summary>
    internal static class OdooWhereExpressionMapper
    {
        public static OdooFilter ToFilter(LambdaExpression predicate)
        {
            var filter = new OdooFilter();
            Add(filter, predicate.Body, predicate.Parameters[0]);
            return filter;
        }

        internal static void Add(OdooFilter filter, Expression expression, ParameterExpression parameter)
        {
            expression = OdooExpressionMapper.Unwrap(expression);
            switch (expression.NodeType)
            {
                case ExpressionType.AndAlso:
                case ExpressionType.OrElse:
                    var binary = (BinaryExpression)expression;
                    filter.Add(expression.NodeType == ExpressionType.AndAlso ? OdooOperator.And.Description() : OdooOperator.Or.Description());
                    Add(filter, binary.Left, parameter);
                    Add(filter, binary.Right, parameter);
                    return;

                case ExpressionType.Not:
                    var operand = OdooExpressionMapper.Unwrap(((UnaryExpression)expression).Operand);
                    if (operand is MethodCallExpression any && any.Method.Name == nameof(Enumerable.Any) && any.Arguments.Count == 2)
                    {
                        // "!" before a related field path means "some related record does not match" in Odoo - "not any" keeps C# meaning
                        filter.Add(new object[] { GetPath(any.Arguments[0], parameter), OdooOperator.NotAny.Description(), ToFilter((LambdaExpression)any.Arguments[1]).ToArray() });
                        return;
                    }
                    filter.Add(OdooOperator.Not.Description());
                    Add(filter, operand, parameter);
                    return;

                case ExpressionType.Equal:
                case ExpressionType.NotEqual:
                case ExpressionType.GreaterThan:
                case ExpressionType.GreaterThanOrEqual:
                case ExpressionType.LessThan:
                case ExpressionType.LessThanOrEqual:
                    filter.Add(ToComparison((BinaryExpression)expression, parameter));
                    return;

                case ExpressionType.Call:
                    filter.Add(ToMethodCondition((MethodCallExpression)expression, parameter));
                    return;

                case ExpressionType.MemberAccess when IsField(expression, parameter):
                    var member = (MemberExpression)expression;
                    // x.PartnerId.HasValue
                    if (member.Member.Name == nameof(Nullable<int>.HasValue) && Nullable.GetUnderlyingType(member.Expression.Type) != null)
                        filter.Add(new object[] { GetPath(member.Expression, parameter), OdooOperator.NotEqualsTo.Description(), false });
                    else
                        filter.Add(new object[] { GetPath(expression, parameter), OdooOperator.EqualsTo.Description(), true });
                    return;
            }

            throw new NotSupportedException($"Condition '{expression}' can not be translated to Odoo domain. Supported: &&, ||, !, ==, !=, <, <=, >, >=, Contains, StartsWith, EndsWith, Any, All.");
        }

        internal static object[] ToComparison(BinaryExpression expression, ParameterExpression parameter)
        {
            var nodeType = expression.NodeType;
            Expression field = expression.Left, value = expression.Right;
            if (!IsField(field, parameter))
            {
                // 100 < x.Amount -> x.Amount > 100
                field = expression.Right;
                value = expression.Left;
                nodeType = nodeType == ExpressionType.GreaterThan ? ExpressionType.LessThan
                    : nodeType == ExpressionType.LessThan ? ExpressionType.GreaterThan
                    : nodeType == ExpressionType.GreaterThanOrEqual ? ExpressionType.LessThanOrEqual
                    : nodeType == ExpressionType.LessThanOrEqual ? ExpressionType.GreaterThanOrEqual
                    : nodeType;
            }
            if (!IsField(field, parameter) || IsField(value, parameter))
                throw new NotSupportedException($"Condition '{expression}' must compare a property with a value, e.g. x => x.Amount > 100.");

            var odooOperator = nodeType == ExpressionType.Equal ? OdooOperator.EqualsTo
                : nodeType == ExpressionType.NotEqual ? OdooOperator.NotEqualsTo
                : nodeType == ExpressionType.GreaterThan ? OdooOperator.GreaterThan
                : nodeType == ExpressionType.GreaterThanOrEqual ? OdooOperator.GreaterThanOrEqualTo
                : nodeType == ExpressionType.LessThan ? OdooOperator.LessThan
                : OdooOperator.LessThanOrEqualTo;

            // Odoo has no null - empty value is false
            return new object[] { GetPath(field, parameter), odooOperator.Description(), ToOdooValue(Evaluate(value), field) ?? false };
        }

        internal static object[] ToMethodCondition(MethodCallExpression call, ParameterExpression parameter)
        {
            var method = call.Method;
            if (method.DeclaringType == typeof(string) && call.Object != null && IsField(call.Object, parameter) && call.Arguments.Count == 1)
            {
                var text = Evaluate(call.Arguments[0]);
                switch (method.Name)
                {
                    case nameof(string.Contains):
                        return new object[] { GetPath(call.Object, parameter), OdooOperator.Like.Description(), text };
                    case nameof(string.StartsWith):
                        return new object[] { GetPath(call.Object, parameter), OdooOperator.EqualsLike.Description(), $"{text}%" };
                    case nameof(string.EndsWith):
                        return new object[] { GetPath(call.Object, parameter), OdooOperator.EqualsLike.Description(), $"%{text}" };
                }
            }

            // Enumerable.Contains(source, item) or list.Contains(item)
            if (method.Name == nameof(Enumerable.Contains) && method.DeclaringType != typeof(string))
            {
                var source = call.Object ?? call.Arguments[0];
                var item = call.Object != null ? call.Arguments[0] : call.Arguments[1];
                if (IsField(item, parameter) && !IsField(source, parameter))
                    return new object[] { GetPath(item, parameter), OdooOperator.In.Description(), ((IEnumerable)Evaluate(source) ?? new object[0]).Cast<object>().Select(x => ToOdooValue(x, item)).ToArray() };
                if (IsField(source, parameter) && !IsField(item, parameter))
                    return new object[] { GetPath(source, parameter), OdooOperator.In.Description(), new[] { Evaluate(item) } };
            }

            if (method.DeclaringType == typeof(Enumerable) && IsField(call.Arguments[0], parameter))
            {
                var path = GetPath(call.Arguments[0], parameter);
                if (method.Name == nameof(Enumerable.Any) && call.Arguments.Count == 1)
                    return new object[] { path, OdooOperator.NotEqualsTo.Description(), false };

                if (method.Name == nameof(Enumerable.Any) && call.Arguments.Count == 2)
                {
                    var condition = ToFilter((LambdaExpression)call.Arguments[1]);
                    // single condition as a field path works in every Odoo version, more conditions need "any" (Odoo 17+)
                    if (condition.Count == 1 && condition[0] is object[] leaf)
                        return new[] { $"{path}.{leaf[0]}", leaf[1], leaf[2] };
                    return new object[] { path, OdooOperator.Any.Description(), condition.ToArray() };
                }

                if (method.Name == nameof(Enumerable.All) && call.Arguments.Count == 2)
                {
                    var condition = ToFilter((LambdaExpression)call.Arguments[1]);
                    condition.Insert(0, OdooOperator.Not.Description());
                    return new object[] { path, OdooOperator.NotAny.Description(), condition.ToArray() };
                }
            }

            throw new NotSupportedException($"Method '{method.Name}' in '{call}' can not be translated to Odoo domain. Supported: string Contains / StartsWith / EndsWith, collection Contains, Any, All.");
        }

        /// <summary>Expression reads a property of the parameter, e.g. <c>x.Name</c>, <c>x.Partner.Country.Code</c>, <c>x.PartnerId.Value</c>.</summary>
        internal static bool IsField(Expression expression, ParameterExpression parameter)
        {
            expression = OdooExpressionMapper.Unwrap(expression);
            if (!(expression is MemberExpression))
                return false;
            while (expression is MemberExpression member)
                expression = OdooExpressionMapper.Unwrap(member.Expression);
            return expression == parameter;
        }

        internal static string GetPath(Expression field, ParameterExpression parameter)
        {
            field = OdooExpressionMapper.Unwrap(field);
            // x.PartnerId.Value -> x.PartnerId
            if (field is MemberExpression member && member.Member.Name == nameof(Nullable<int>.Value) && Nullable.GetUnderlyingType(member.Expression.Type) != null)
                field = member.Expression;
            return OdooExpressionMapper.GetOdooPropertyPath(Expression.Lambda(field, parameter));
        }

        internal static object Evaluate(Expression expression)
        {
            if (expression is ConstantExpression constant)
                return constant.Value;
            return Expression.Lambda<Func<object>>(Expression.Convert(expression, typeof(object))).Compile()();
        }

        /// <summary>Compiler compares enums as numbers (<c>(int)x.Type == 1</c>) - the value gets back the enum type of the property, so it is sent as Odoo value.</summary>
        internal static object ToOdooValue(object value, Expression field)
        {
            var fieldType = OdooExpressionMapper.Unwrap(field).Type;
            var enumType = Nullable.GetUnderlyingType(fieldType) ?? fieldType;
            return value != null && enumType.IsEnum && !(value is Enum) ? Enum.ToObject(enumType, value) : value;
        }
    }
}
