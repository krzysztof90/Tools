using Jint.Parser.Ast;
using System.Linq;

namespace ToolsNugetExtensionJint
{
    public static class JIntExtension
    {
        public static object GetObjectValue(this Expression expression)
        {
            if (expression is UnaryExpression unary)
                return -GetIntValue(unary.Argument);
            return ((Literal)expression).Value;
        }

        public static string GetStringValue(this Expression expression)
        {
            return (string)((Literal)expression).Value;
        }
        public static string GetStringValue(this IPropertyKeyExpression expression)
        {
            return (string)((Literal)expression).Value;
        }

        public static int GetIntValue(this Expression expression)
        {
            return (int)GetDoubleValue(expression);
        }

        public static double GetDoubleValue(this Expression expression)
        {
            return (double)((Literal)expression).Value;
        }

        public static bool GetBoolValue(this Expression expression)
        {
            return (bool)((Literal)expression).Value;
        }

        public static Property GetProperty(this ObjectExpression expression, string propertyName)
        {
            return expression.Properties.SingleOrDefault(e => e.Key.GetStringValue() == propertyName);
        }
    }
}
