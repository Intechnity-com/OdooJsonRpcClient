using System;
using System.Linq.Expressions;
using System.Reflection;

namespace PortaCapena.OdooJsonRpcClient.Request
{
    /// <summary>
    /// Navigation property of an Include / ThenInclude expression, e.g. <c>x =&gt; x.Partner</c>.
    /// </summary>
    internal static class OdooNavigationExpression
    {
        public static PropertyInfo GetProperty(LambdaExpression navigation)
        {
            var body = navigation.Body;
            while (body is UnaryExpression unary && (unary.NodeType == ExpressionType.Convert || unary.NodeType == ExpressionType.ConvertChecked))
                body = unary.Operand;

            if (body is MemberExpression member && member.Member is PropertyInfo property && member.Expression == navigation.Parameters[0])
                return property;

            throw new ArgumentException($"Include expects a navigation property of the model, e.g. x => x.Partner (got '{navigation}')", nameof(navigation));
        }
    }
}
