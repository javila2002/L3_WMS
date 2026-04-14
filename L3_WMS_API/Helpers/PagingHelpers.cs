using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Helpers
{
    public static class PagingHelpers
    {
        public static Type ResolvePropertyType(Type type, string fieldPath)
        {
            var current = type;
            foreach (var part in fieldPath.Split('.', StringSplitOptions.RemoveEmptyEntries))
            {
                var prop = current.GetProperty(part);
                if (prop is null)
                {
                    return typeof(string);
                }

                current = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            }

            return current;
        }

        public static IQueryable<T> ApplyFilter<T>(
            IQueryable<T> query,
            string field,
            string op,
            string value,
            Type propertyType)
        {
            op = op.ToLowerInvariant();

            var parameter = Expression.Parameter(typeof(T), "e");
            var memberAccess = BuildMemberAccess(parameter, field);
            var typedMember = memberAccess.Type == propertyType
                ? memberAccess
                : Expression.Convert(memberAccess, propertyType);

            Expression? body = null;

            if (propertyType == typeof(int))
            {
                if (!int.TryParse(value, out var parsed))
                {
                    return query;
                }

                var constant = Expression.Constant(parsed, propertyType);
                body = op switch
                {
                    "equals" => Expression.Equal(typedMember, constant),
                    "notequals" => Expression.NotEqual(typedMember, constant),
                    "lessthan" => Expression.LessThan(typedMember, constant),
                    "lessthanorequals" => Expression.LessThanOrEqual(typedMember, constant),
                    "greaterthan" => Expression.GreaterThan(typedMember, constant),
                    "greaterthanorequals" => Expression.GreaterThanOrEqual(typedMember, constant),
                    _ => null
                };
            }
            else if (propertyType == typeof(long))
            {
                if (!long.TryParse(value, out var parsed))
                {
                    return query;
                }

                var constant = Expression.Constant(parsed, propertyType);
                body = op switch
                {
                    "equals" => Expression.Equal(typedMember, constant),
                    "notequals" => Expression.NotEqual(typedMember, constant),
                    "lessthan" => Expression.LessThan(typedMember, constant),
                    "lessthanorequals" => Expression.LessThanOrEqual(typedMember, constant),
                    "greaterthan" => Expression.GreaterThan(typedMember, constant),
                    "greaterthanorequals" => Expression.GreaterThanOrEqual(typedMember, constant),
                    _ => null
                };
            }
            else if (propertyType == typeof(decimal))
            {
                if (!decimal.TryParse(value, out var parsed))
                {
                    return query;
                }

                var constant = Expression.Constant(parsed, propertyType);
                body = op switch
                {
                    "equals" => Expression.Equal(typedMember, constant),
                    "notequals" => Expression.NotEqual(typedMember, constant),
                    "lessthan" => Expression.LessThan(typedMember, constant),
                    "lessthanorequals" => Expression.LessThanOrEqual(typedMember, constant),
                    "greaterthan" => Expression.GreaterThan(typedMember, constant),
                    "greaterthanorequals" => Expression.GreaterThanOrEqual(typedMember, constant),
                    _ => null
                };
            }
            else if (propertyType == typeof(DateTime))
            {
                if (!DateTime.TryParse(value, out var parsed))
                {
                    return query;
                }

                var constant = Expression.Constant(parsed, propertyType);
                body = op switch
                {
                    "equals" => Expression.Equal(typedMember, constant),
                    "notequals" => Expression.NotEqual(typedMember, constant),
                    "lessthan" => Expression.LessThan(typedMember, constant),
                    "lessthanorequals" => Expression.LessThanOrEqual(typedMember, constant),
                    "greaterthan" => Expression.GreaterThan(typedMember, constant),
                    "greaterthanorequals" => Expression.GreaterThanOrEqual(typedMember, constant),
                    _ => null
                };
            }
            else
            {
                var constant = Expression.Constant(value, typeof(string));
                var notNull = Expression.NotEqual(typedMember, Expression.Constant(null, typedMember.Type));

                body = op switch
                {
                    "equals" => Expression.Equal(typedMember, constant),
                    "notequals" => Expression.NotEqual(typedMember, constant),
                    "contains" => Expression.AndAlso(
                        notNull,
                        Expression.Call(typedMember, nameof(string.Contains), Type.EmptyTypes, constant)),
                    "startswith" => Expression.AndAlso(
                        notNull,
                        Expression.Call(typedMember, nameof(string.StartsWith), Type.EmptyTypes, constant)),
                    "endswith" => Expression.AndAlso(
                        notNull,
                        Expression.Call(typedMember, nameof(string.EndsWith), Type.EmptyTypes, constant)),
                    _ => null
                };
            }

            if (body is null)
            {
                return query;
            }

            var predicate = Expression.Lambda<Func<T, bool>>(body, parameter);
            return query.Where(predicate);
        }

        private static Expression BuildMemberAccess(Expression parameter, string fieldPath)
        {
            Expression current = parameter;
            foreach (var part in fieldPath.Split('.', StringSplitOptions.RemoveEmptyEntries))
            {
                current = Expression.PropertyOrField(current, part);
            }

            return current;
        }
    }
}
